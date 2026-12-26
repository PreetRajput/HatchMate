using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos.PetDtos;
using System.Security.Claims;
using WebApplication1.services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class PetController : ControllerBase
{
    private readonly PetService _petService;

    public PetController(PetService petService)
    {
        _petService = petService;
    }

    [HttpPost]
    public async Task<ActionResult<PetInfoDto>> CreatePet(
        [FromBody] PetInfoDto dto,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        return Ok(await _petService.CreatePetAsync(dto, userId, cancellationToken));
    }

    [HttpGet]
    public async Task<ActionResult<PetInfoDto>> GetPet(CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var pet = await _petService.GetPetAsync(userId, cancellationToken);
        if (pet == null)
            return NotFound();
        return Ok(pet);
    }
}
