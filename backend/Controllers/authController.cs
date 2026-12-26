using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos.GitHubDtos;
using models.Dtos.UserDtos;
using WebApplication1.services;

namespace WebApplication1.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/[controller]")]
public sealed class authController : ControllerBase
{
    private readonly UserService _userService;
    private readonly GitHubService _gitHubService;

    public authController(UserService userService, GitHubService gitHubService)
    {
        _userService = userService;
        _gitHubService = gitHubService;
    }

    [HttpGet("github-config")]
    public ActionResult<GitHubConfigDto> GetGitHubConfig()
    {
        return Ok(new GitHubConfigDto
        {
            ClientId = _gitHubService.GetClientId(),
            RedirectUri = _gitHubService.GetRedirectUri(),
            Scope = _gitHubService.GetScope(),
            AuthUrl = _gitHubService.GetAuthorizationUrl()
        });
    }

    [HttpPost("github-login")]
    public async Task<ActionResult<UserAuthResponseDto>> GitHubLogin(
        [FromBody] GitHubCodeDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.code))
            return BadRequest("An OAuth authorization code is required.");

        var token = await _gitHubService.ExchangeCodeForTokenAsync(dto, cancellationToken);
        var user = await _gitHubService.ExchangeTokenForInfo(token, cancellationToken);
        if (user == null || string.IsNullOrWhiteSpace(user.Email))
            return Unauthorized("GitHub authentication could not be verified.");

        return Ok(await _userService.UpsertAndAuthenticate(user, cancellationToken));
    }

    // Kept temporarily for clients that still perform the two-step flow. It does
    // not issue a HatchMate token and can be removed after client migration.
    [Obsolete("Use github-login, which verifies the code and issues the JWT in one server-side flow.")]
    [HttpPost("githubCollect")]
    public async Task<ActionResult<UserInfoDto>> GetGitHubUser(
        [FromBody] GitHubCodeDto dto,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.code))
            return BadRequest("An OAuth authorization code is required.");

        var token = await _gitHubService.ExchangeCodeForTokenAsync(dto, cancellationToken);
        var user = await _gitHubService.ExchangeTokenForInfo(token, cancellationToken);
        return user == null ? Unauthorized("GitHub authentication failed.") : Ok(user);
    }
}
