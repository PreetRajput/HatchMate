using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos.EmoteSeedDtos;
using models.Dtos.PetDtos;
using WebApplication1.services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class SeedController : ControllerBase
{
    private readonly SeedService _seedService;

    public SeedController(SeedService seedService)
    {
        _seedService = seedService;
    }

    [HttpPost]
    public async Task<ActionResult<List<EmoteInfoDto>>> GetEmotes(
        [FromBody] PetDto dto,
        CancellationToken cancellationToken)
    {
        return Ok(await _seedService.GetEmotes(dto, cancellationToken));
    }
}
