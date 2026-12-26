using AutoMapper;
using models.Dtos.UserDtos;
using models.Entities;
using MongoDB.Driver;

namespace WebApplication1.services // Replace with your Service project namespace
{
    public class UserService
    {
        // Dependencies (JWT service, Mapper, and MongoDB collection)
        private readonly JWTservice _jwt;
        private readonly IMongoCollection<UserEntity> _users;

        public UserService(JWTservice jwt, MongoDBService mongo)
        {
            _jwt = jwt;
            _users = mongo.GetCollection<UserEntity>("UserDetails"); 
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
