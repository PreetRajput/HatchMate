using AutoMapper;
using models.Dtos.EmoteSeedDtos;
using models.Dtos.PetDtos;
using models.Entities;
using MongoDB.Driver;

namespace WebApplication1.services
{
    public class SeedService
    {
        public readonly IMongoCollection<EmoteSeedEntity> _emotes;
        private readonly IMapper _mapper;

        public SeedService(MongoDBService mongo, IMapper mapper)
        {
            _emotes = mongo.GetCollection<EmoteSeedEntity>("EmoteDetails");
            _mapper = mapper;
        }
        public async Task<List<EmoteInfoDto>> GetEmotes(PetDto dto, CancellationToken cancellationToken = default)
        {
            var filter = Builders<EmoteSeedEntity>.Filter.And(
                Builders<EmoteSeedEntity>.Filter.Lte(t => t.Unlock_Level, dto.Pet_Level),
                Builders<EmoteSeedEntity>.Filter.Eq(t => t.Pet_Type, dto.Pet_Type));
            var listOfEmotes = await _emotes.Find(filter).ToListAsync(cancellationToken);
            return listOfEmotes.Select(_mapper.Map<EmoteInfoDto>).ToList();
        }
    }
}
