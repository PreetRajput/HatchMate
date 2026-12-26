using AutoMapper;
using models.Dtos.TaskDtos;
using models.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace WebApplication1.services;

public class TaskService
{
    private const int TaskXp = 10;
    internal const int DailyXpCap = 100;

    private readonly IMongoCollection<TaskEntity> _tasks;
    private readonly IMongoCollection<LogEntity> _logs;
    private readonly IMongoCollection<UserEntity> _users;
    private readonly IMongoCollection<LevelSeedEntity> _level;
    private readonly IMapper _mapper;

    public TaskService(MongoDBService mongo, IMapper mapper)
    {
        _tasks = mongo.GetCollection<TaskEntity>("TaskDetails");
        _logs = mongo.GetCollection<LogEntity>("LogDetails");
        _users = mongo.GetCollection<UserEntity>("UserDetails");
        _level = mongo.GetCollection<LevelSeedEntity>("LevelDetails");
        _mapper = mapper;
    }

    public async Task<List<TaskItemDto>> AddTask(TaskListDto dto, Guid userId, CancellationToken cancellationToken = default)
    {
        var tasks = new List<TaskItemDto>();
        foreach (var task in dto.Tasks.Where(task => !string.IsNullOrWhiteSpace(task)))
        {
            var entity = new TaskEntity
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Task = task.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            await _tasks.InsertOneAsync(entity, cancellationToken: cancellationToken);
            tasks.Add(_mapper.Map<TaskItemDto>(entity));
        }

        return tasks;
    }

    public async Task<int> UpdateTask(TasksIdDto dto, Guid userId, CancellationToken cancellationToken = default)
    {
        foreach (var taskId in dto.TaskIds.Distinct())
        {
            var ownershipFilter = Builders<TaskEntity>.Filter.And(
                Builders<TaskEntity>.Filter.Eq(task => task.UserId, userId),
                Builders<TaskEntity>.Filter.Eq(task => task.Id, taskId));

            if (dto.IsCompleted)
            {
                var transitioned = await _tasks.UpdateOneAsync(
                    Builders<TaskEntity>.Filter.And(
                        ownershipFilter,
                        Builders<TaskEntity>.Filter.Eq(task => task.IsCompleted, false)),
                    Builders<TaskEntity>.Update.Set(task => task.IsCompleted, true),
                    cancellationToken: cancellationToken);

                if (transitioned.ModifiedCount == 1)
                    await GrantXpOnceAsync(userId, taskId, cancellationToken);
            }
            else
            {
                await _tasks.UpdateOneAsync(
                    ownershipFilter,
                    Builders<TaskEntity>.Update.Set(task => task.IsCompleted, false),
                    cancellationToken: cancellationToken);
            }
        }

        return await UpdatePetLevelAsync(userId, cancellationToken);
    }

    private async Task GrantXpOnceAsync(Guid userId, Guid taskId, CancellationToken cancellationToken)
    {
        var filter = Builders<LogEntity>.Filter.And(
            Builders<LogEntity>.Filter.Eq(log => log.UserId, userId),
            Builders<LogEntity>.Filter.Eq(log => log.TaskId, taskId));
        var log = new LogEntity
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TaskId = taskId,
            ExpGrantedDate = DateTime.UtcNow.Date,
            ExpGranted = TaskXp
        };

        var result = await _logs.UpdateOneAsync(
            filter,
            Builders<LogEntity>.Update
                .SetOnInsert(value => value.Id, log.Id)
                .SetOnInsert(value => value.UserId, log.UserId)
                .SetOnInsert(value => value.TaskId, log.TaskId)
                .SetOnInsert(value => value.ExpGrantedDate, log.ExpGrantedDate)
                .SetOnInsert(value => value.ExpGranted, log.ExpGranted),
            new UpdateOptions { IsUpsert = true },
            cancellationToken);

        if (result.UpsertedId != null && !result.UpsertedId.IsBsonNull)
            await UpdateXp(userId, cancellationToken);
    }

    private async Task UpdateXp(Guid userId, CancellationToken cancellationToken)
    {
        var filter = Builders<UserEntity>.Filter.Eq(user => user.Id, userId);
        var currentDate = DateTime.UtcNow.Date;
        var updates = new PipelineUpdateDefinition<UserEntity>(new[]
        {
            new BsonDocument("$set", new BsonDocument
            {
                {
                    "TodayXp",
                    new BsonDocument("$cond", new BsonArray
                    {
                        new BsonDocument("$ne", new BsonArray { "$LastExpGrantedDate", currentDate }),
                        TaskXp,
                        new BsonDocument("$min", new BsonArray
                        {
                            DailyXpCap,
                            new BsonDocument("$add", new BsonArray { "$TodayXp", TaskXp })
                        })
                    })
                },
                { "LastExpGrantedDate", currentDate },
                {
                    "TotalTaskXp",
                    new BsonDocument("$add", new BsonArray
                    {
                        "$TotalTaskXp",
                        new BsonDocument("$cond", new BsonArray
                        {
                            new BsonDocument("$ne", new BsonArray { "$LastExpGrantedDate", currentDate }),
                            TaskXp,
                            new BsonDocument("$max", new BsonArray
                            {
                                0,
                                new BsonDocument("$min", new BsonArray
                                {
                                    TaskXp,
                                    new BsonDocument("$subtract", new BsonArray { DailyXpCap, "$TodayXp" })
                                })
                            })
                        })
                    })
                }
            })
        });

        await _users.UpdateOneAsync(filter, updates, cancellationToken: cancellationToken);
    }

    private async Task<int> UpdatePetLevelAsync(Guid userId, CancellationToken cancellationToken)
    {
        var userTotalXp = await _users.Find(user => user.Id == userId)
            .Project(user => user.TotalTaskXp)
            .FirstOrDefaultAsync(cancellationToken);
        return await _level.Find(level => level.RequiredXp <= userTotalXp)
            .SortByDescending(level => level.RequiredXp)
            .Project(level => level.Level)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> EditGoalAsync(Guid userId, Guid taskId, string text, CancellationToken cancellationToken)
    {
        var result = await _tasks.UpdateOneAsync(
            task => task.UserId == userId && task.Id == taskId,
            Builders<TaskEntity>.Update.Set(task => task.Task, text.Trim()),
            cancellationToken: cancellationToken);
        return result.MatchedCount == 1;
    }

    public Task<DeleteResult> DeleteTask(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TaskEntity>.Filter.And(
            Builders<TaskEntity>.Filter.Eq(task => task.UserId, userId),
            Builders<TaskEntity>.Filter.Eq(task => task.Id, id));
        return _tasks.DeleteOneAsync(filter, cancellationToken);
    }

    public async Task<List<TaskItemDto>> RetrieveInCompleteTasks(Guid userId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TaskEntity>.Filter.And(
            Builders<TaskEntity>.Filter.Eq(task => task.UserId, userId),
            Builders<TaskEntity>.Filter.Eq(task => task.IsCompleted, false));
        var entities = await _tasks.Find(filter).ToListAsync(cancellationToken);
        return entities.Select(_mapper.Map<TaskItemDto>).ToList();
    }

    public async Task<TaskElementDto> RetrieveSomeCompletedTasks(Guid userId, int skip, int take, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TaskEntity>.Filter.And(
            Builders<TaskEntity>.Filter.Eq(task => task.UserId, userId),
            Builders<TaskEntity>.Filter.Eq(task => task.IsCompleted, true));
        var totalCount = await _tasks.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var entities = await _tasks.Find(filter)
            .SortByDescending(task => task.CreatedAt)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(cancellationToken);

        return new TaskElementDto
        {
            Tasks = entities.Select(_mapper.Map<TaskItemDto>).ToList(),
            HasMoreTask = skip + entities.Count < totalCount
        };
    }
}
