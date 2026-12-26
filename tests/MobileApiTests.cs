using HatchMate.Api;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace HatchMate.Tests;

public class MobileApiTests
{
    [Fact]
    public async Task EditSendsTheExistingIdAndAcceptsAnEmpty204()
    {
        var id = Guid.NewGuid();
        using var http = Client(async request =>
        {
            Assert.Equal(HttpMethod.Put, request.Method);
            Assert.Equal($"/api/Task/{id}", request.RequestUri!.AbsolutePath);
            var body = await request.Content!.ReadFromJsonAsync<EditGoalDto>();
            Assert.Equal("Read\nBefore bed", body!.Text);
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        });
        await new TaskClient(http).EditGoalAsync(id, new EditGoalDto { Text = "Read\nBefore bed" });
    }

    [Fact]
    public async Task SummaryReadsTheSignedInUsersProgress()
    {
        using var http = Client(request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("/api/Users", request.RequestUri!.PathAndQuery);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new models.Dtos.UserDtos.DashboardDto("Maya", 2, 4, 20, 3))
            });
        });
        var summary = await new UsersClient(http).GetDashboardAsync();
        Assert.Equal(("Maya", 2, 4, 20, 3),
            (summary.Username, summary.CompletedCount, summary.StreakDays, summary.Energy, summary.Level));
    }

    private static HttpClient Client(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) =>
        new(new Handler(respond)) { BaseAddress = new Uri("https://hatchmate.test/") };

    private sealed class Handler(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => respond(request);
    }
}
