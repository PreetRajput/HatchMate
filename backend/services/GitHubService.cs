using models.Dtos.GitHubDtos;
using models.Dtos.UserDtos;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace WebApplication1.services
{
    public class GitHubService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _client;
        private readonly string _clientSecret;
        private readonly string _clientId;
        private readonly string _redirectUri;

        public GitHubService(IConfiguration config, HttpClient client)
        {
            _config = config;
            _client = client;
            
            // Load configuration values
            _clientId = _config["GitHub:ClientId"] ?? throw new InvalidOperationException("GitHub:ClientId is not configured");
            _clientSecret = _config["GitHub:ClientSecret"] ?? throw new InvalidOperationException("GitHub:ClientSecret is not configured");
            _redirectUri = _config["GitHub:RedirectUri"] ?? throw new InvalidOperationException("GitHub:RedirectUri is not configured");
        }

        public string GetAuthorizationUrl()
        {
            var scope = _config["GitHub:Scope"] ?? "read:user user:email";
            return QueryHelpers.AddQueryString("https://github.com/login/oauth/authorize", new Dictionary<string, string?>
            {
                ["client_id"] = _clientId,
                ["redirect_uri"] = _redirectUri,
                ["scope"] = scope
            });
        }

        public string GetClientId() => _clientId;
        public string GetRedirectUri() => _redirectUri;
        public string GetScope() => _config["GitHub:Scope"] ?? "read:user user:email";

        public async Task<GitHubTokenDto?> ExchangeCodeForTokenAsync(GitHubCodeDto dto, CancellationToken cancellationToken = default)
        {
            var parameters = new Dictionary<string, string>
            {
                { "client_id", _clientId },
                { "client_secret", _clientSecret },
                { "code", dto.code },
                { "redirect_uri", _redirectUri }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://github.com/login/oauth/access_token")
            {
                Content = new FormUrlEncodedContent(parameters)
            };
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await _client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<GitHubTokenDto>(cancellationToken: cancellationToken);
        }

        public async Task<UserInfoDto?> ExchangeTokenForInfo(GitHubTokenDto? dto, CancellationToken cancellationToken = default)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.access_token))
                return null;

            using var userRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user");
            userRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", dto.access_token);
            using var userResponse = await _client.SendAsync(userRequest, cancellationToken);
            if (!userResponse.IsSuccessStatusCode)
                return null;

            var user = await userResponse.Content.ReadFromJsonAsync<UserInfoDto>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, cancellationToken);
            if (user == null)
                return null;

            using var emailRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user/emails");
            emailRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", dto.access_token);
            using var emailResponse = await _client.SendAsync(emailRequest, cancellationToken);
            if (emailResponse.IsSuccessStatusCode)
            {
                var emails = await emailResponse.Content.ReadFromJsonAsync<List<GitHubEmailDto>>(cancellationToken: cancellationToken);
                user.Email = emails?.FirstOrDefault(email => email.Primary && email.Verified)?.Email
                    ?? emails?.FirstOrDefault(email => email.Verified)?.Email;
            }

            return user;
        }

        private sealed record GitHubEmailDto(string Email, bool Primary, bool Verified);
    }
}
