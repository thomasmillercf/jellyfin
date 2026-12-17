using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Jellyfin.Api.Models.UserDtos;
using Jellyfin.Extensions.Json;
using MediaBrowser.Model.Dto;
using Xunit;

namespace Jellyfin.Server.Integration.Tests.Controllers
{
    public sealed class ProfilePinControllerTests : IClassFixture<JellyfinApplicationFactory>
    {
        private const string KidName = "pinKid";
        private const string KidPassword = "kidPa$$word1";

        private readonly JellyfinApplicationFactory _factory;
        private readonly JsonSerializerOptions _jsonOptions = JsonDefaults.Options;

        public ProfilePinControllerTests(JellyfinApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ProfilePin_FullFlow()
        {
            var ct = TestContext.Current.CancellationToken;
            var admin = _factory.CreateClient();
            admin.DefaultRequestHeaders.AddAuthHeader(await AuthHelper.CompleteStartupAsync(admin));
            var adminDto = await AuthHelper.GetUserDtoAsync(admin);

            // Create a user with a password and sign in as them.
            using (var create = await admin.PostAsJsonAsync("Users/New", new CreateUserByName { Name = KidName, Password = KidPassword }, _jsonOptions, ct))
            {
                Assert.Equal(HttpStatusCode.OK, create.StatusCode);
            }

            var kid = _factory.CreateClient();
            kid.DefaultRequestHeaders.AddAuthHeader(await SignInAsync(kid, KidName, KidPassword, "42"));
            var kidDto = await AuthHelper.GetUserDtoAsync(kid);

            Assert.False(await HasPinAsync(kid, null));

            // Setting a PIN needs the user's password and 4 to 6 digits.
            await AssertStatus(HttpStatusCode.Forbidden, kid.PostAsJsonAsync("Users/Pin", new UpdateUserPin { NewPin = "2468" }, _jsonOptions, ct));
            await AssertStatus(HttpStatusCode.BadRequest, kid.PostAsJsonAsync("Users/Pin", new UpdateUserPin { CurrentPw = KidPassword, NewPin = "12" }, _jsonOptions, ct));
            await AssertStatus(HttpStatusCode.NoContent, kid.PostAsJsonAsync("Users/Pin", new UpdateUserPin { CurrentPw = KidPassword, NewPin = "2468" }, _jsonOptions, ct));
            Assert.True(await HasPinAsync(kid, null));

            // Only the user and administrators can see whether a PIN is set.
            Assert.True(await HasPinAsync(admin, kidDto.Id));
            await AssertStatus(HttpStatusCode.Forbidden, kid.GetAsync($"Users/Pin?userId={adminDto.Id}", ct));

            // The PIN is never part of the user's public details.
            var publicJson = await admin.GetStringAsync($"Users/{kidDto.Id}", ct);
            Assert.DoesNotContain("PBKDF2", publicJson, StringComparison.Ordinal);

            await AssertStatus(HttpStatusCode.Forbidden, Verify(kid, "1357"));
            await AssertStatus(HttpStatusCode.NoContent, Verify(kid, "2468"));

            // Wrong guesses lock the PIN, even for the right one.
            for (var i = 0; i < 4; i++)
            {
                await AssertStatus(HttpStatusCode.Forbidden, Verify(kid, "0000"));
            }

            await AssertStatus(HttpStatusCode.TooManyRequests, Verify(kid, "0000"));
            await AssertStatus(HttpStatusCode.TooManyRequests, Verify(kid, "2468"));

            // Signing in with the password, here on another device, ends the lockout.
            await SignInAsync(_factory.CreateClient(), KidName, KidPassword, "43");
            await AssertStatus(HttpStatusCode.NoContent, Verify(kid, "2468"));

            // A user without a password can't be given a PIN, since anyone could open the profile anyway.
            using (var create = await admin.PostAsJsonAsync("Users/New", new CreateUserByName { Name = "pinNoPassword" }, _jsonOptions, ct))
            {
                var noPassword = await create.Content.ReadFromJsonAsync<UserDto>(_jsonOptions, ct);
                await AssertStatus(HttpStatusCode.BadRequest, admin.PostAsJsonAsync($"Users/Pin?userId={noPassword!.Id}", new UpdateUserPin { NewPin = "2468" }, _jsonOptions, ct));
            }

            // An empty user id means the caller.
            Assert.True(await HasPinAsync(kid, Guid.Empty));

            // An administrator can remove another user's PIN without that user's password.
            await AssertStatus(HttpStatusCode.NoContent, admin.PostAsJsonAsync($"Users/Pin?userId={kidDto.Id}", new UpdateUserPin(), _jsonOptions, ct));
            Assert.False(await HasPinAsync(kid, null));
            await AssertStatus(HttpStatusCode.NotFound, Verify(kid, "2468"));
        }

        [Fact]
        public async Task ProfilePin_NoToken_Unauthorized()
        {
            var client = _factory.CreateClient();
            await AssertStatus(HttpStatusCode.Unauthorized, Verify(client, "2468"));
        }

        private static async Task AssertStatus(HttpStatusCode expected, Task<HttpResponseMessage> request)
        {
            using var response = await request;
            Assert.Equal(expected, response.StatusCode);
        }

        private Task<HttpResponseMessage> Verify(HttpClient client, string pin)
            => client.PostAsJsonAsync("Users/Pin/Verify", new VerifyUserPin { Pin = pin }, _jsonOptions, TestContext.Current.CancellationToken);

        private async Task<bool> HasPinAsync(HttpClient client, Guid? userId)
        {
            var url = userId is null ? "Users/Pin" : $"Users/Pin?userId={userId}";
            var status = await client.GetFromJsonAsync<UserPinStatusDto>(url, _jsonOptions, TestContext.Current.CancellationToken);
            Assert.NotNull(status);
            return status.HasPin;
        }

        private async Task<string> SignInAsync(HttpClient client, string name, string password, string deviceId)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "Users/AuthenticateByName");
            request.Headers.TryAddWithoutValidation(AuthHelper.AuthHeaderName, AuthHelper.DummyAuthHeader.Replace("69420", deviceId, StringComparison.Ordinal));
            request.Content = JsonContent.Create(new AuthenticateUserByName { Username = name, Pw = password }, options: _jsonOptions);
            using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
            response.EnsureSuccessStatusCode();
            using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken), cancellationToken: TestContext.Current.CancellationToken);
            return json.RootElement.GetProperty("AccessToken").GetString()!;
        }
    }
}
