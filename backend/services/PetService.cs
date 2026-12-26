using AutoMapper;
using models.Dtos.PetDtos;
using models.Entities;
using MongoDB.Driver;

namespace WebApplication1.services;

public class PetService
{
    private readonly IMongoCollection<PetEntity> _pets;
    private readonly IMapper _mapper;

    public PetService(MongoDBService mongo, IMapper mapper)
    {
        _pets = mongo.GetCollection<PetEntity>("PetDetails");
        _mapper = mapper;
    }

    public async Task<PetInfoDto> CreatePetAsync(PetInfoDto dto, Guid userId, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<PetEntity>(dto);
        entity.Id = Guid.NewGuid();
        entity.UserId = userId;
        await _pets.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return _mapper.Map<PetInfoDto>(entity);
    }

    public async Task<PetInfoDto?> GetPetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var entity = await _pets.Find(pet => pet.UserId == userId)
            .FirstOrDefaultAsync(cancellationToken);
        return entity == null ? null : _mapper.Map<PetInfoDto>(entity);
    }
}
