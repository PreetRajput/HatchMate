using AutoMapper;
using models.Dtos.UserDtos;
using models.Entities;
using MongoDB.Driver;

namespace WebApplication1.services // Replace with your Service project namespace
{
    public class UserService
    {
        // Dependencies (JWT service, Mapper, and MongoDB collection)
        private readonly MongoDBService _mongo;
        private readonly JWTservice _jwt;
        private readonly IMongoCollection<UserEntity> _users;

        public UserService(JWTservice jwt, MongoDBService mongo)
        {
            _mongo = mongo;
            _jwt = jwt;
            _users = mongo.GetCollection<UserEntity>("UserDetails"); 
        }

        public async Task<DashboardDto?> GetDashboardAsync(Guid userId, CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow.Date;
            var user = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync(cancellationToken);
            if (user is null) return null;

            var completed = await _mongo.GetCollection<TaskEntity>("TaskDetails")
                .CountDocumentsAsync(t => t.UserId == userId && t.IsCompleted, cancellationToken: cancellationToken);
            var level = await _mongo.GetCollection<LevelSeedEntity>("LevelDetails")
                .Find(l => l.RequiredXp <= user.TotalTaskXp).SortByDescending(l => l.RequiredXp)
                .Project(l => l.Level).FirstOrDefaultAsync(cancellationToken);

            // XP logs use UTC midnight. Count each active date once, even after undoing a goal.
            var dates = await _mongo.GetCollection<LogEntity>("LogDetails")
                .Distinct(log => log.ExpGrantedDate, log => log.UserId == userId)
                .ToListAsync(cancellationToken);
            var energy = user.LastExpGrantedDate.Date == today
                ? Math.Clamp(user.TodayXp * 100 / TaskService.DailyXpCap, 0, 100) : 0;
            return new DashboardDto(user.Username, (int)completed,
                CountStreak(dates.OrderDescending(), today), energy, level);
        }

        public static int CountStreak(IEnumerable<DateTime> descendingDays, DateTime today)
        {
            var expected = today;
            var streak = 0;
            foreach (var day in descendingDays)
            {
                if (streak == 0 && day == today.AddDays(-1)) expected = day;
                if (day != expected) break;
                streak++;
                expected = expected.AddDays(-1);
            }
            return streak;
        }

        public async Task<UserAuthResponseDto> UpsertAndAuthenticate(UserInfoDto userInfo, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userInfo.Email))
                throw new InvalidOperationException("GitHub did not return a verified email address.");

            var filter = Builders<UserEntity>.Filter.Eq(u => u.Email, userInfo.Email);
            var userEntity = await _users.Find(filter).FirstOrDefaultAsync();
            var isNewUser = userEntity == null;
            if (userEntity == null)
            {
                userEntity = new UserEntity { Id = Guid.NewGuid(), Email = userInfo.Email };
                await _users.InsertOneAsync(userEntity, cancellationToken: cancellationToken);
            }

            var token = _jwt.GenerateToken(userEntity.Id, userEntity.Email!);

            return new UserAuthResponseDto
            {
                Token = token,
                IsNewUser = isNewUser,
            };
        }

        public async Task CreateOneEntity(UserAppRelatedInfoDto dto, string email, Guid userId, CancellationToken cancellationToken = default)
        {
            var update = Builders<UserEntity>.Update
                .Set(u => u.Username, dto.Username)
                .SetOnInsert(u => u.Email, email)
                .SetOnInsert(u => u.Id, userId);
            await _users.UpdateOneAsync(
                Builders<UserEntity>.Filter.Eq(u => u.Id, userId),
                update,
                new UpdateOptions { IsUpsert = true },
                cancellationToken);
        }
    }
}
