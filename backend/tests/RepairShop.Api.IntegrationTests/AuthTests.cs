using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;

namespace RepairShop.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class AuthTests
{
    private readonly ApiFactory _factory;

    public AuthTests(ApiFactory factory) => _factory = factory;

    [IntegrationFact]
    public async Task Login_returns_permissions_and_sets_httponly_refresh_cookie()
    {
        var http = _factory.CreateClient();
        var res = await http.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@local", password = "Admin123456" });
        var data = await res.DataAsync();

        data.GetProperty("permissions").EnumerateArray().Select(p => p.GetString()).Should().Contain("admin");
        var cookie = res.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("rs_refresh="));
        cookie.Should().Contain("httponly").And.Contain("path=/api/v1/auth").And.Contain("samesite=strict");
    }

    [IntegrationFact]
    public async Task Wrong_password_is_401_in_spanish()
    {
        var http = _factory.CreateClient();
        var res = await http.PostAsJsonAsync("/api/v1/auth/login", new { email = "tech@local", password = "incorrecta123" });
        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await res.Content.ReadAsStringAsync()).Should().Contain("incorrectos");
    }

    [IntegrationFact]
    public async Task Refresh_requires_csrf_header_and_rotates_the_token()
    {
        var client = await ApiClient.LoginAsync(_factory);

        var withoutHeader = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        client.Http.DefaultRequestHeaders.Remove("X-RS-Refresh");
        (await client.Http.SendAsync(withoutHeader)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        client.Http.DefaultRequestHeaders.Add("X-RS-Refresh", "1");

        var first = await (await client.Post("/auth/refresh")).DataAsync();
        var second = await (await client.Post("/auth/refresh")).DataAsync();
        first.Str("accessToken").Should().NotBe(second.Str("accessToken"));
    }

    [IntegrationFact]
    public async Task Logout_all_invalidates_existing_access_tokens()
    {
        var client = await ApiClient.LoginAsync(_factory, "recepcion@local", "Recepcion123");
        (await client.Get("/auth/me")).StatusCode.Should().Be(HttpStatusCode.OK);

        (await client.Post("/auth/logout-all")).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.Get("/auth/me")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await client.Post("/auth/refresh")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [IntegrationFact]
    public async Task Concurrent_refresh_with_same_cookie_keeps_one_active_branch()
    {
        var http = RawClient();
        var cookieA = await LoginCookieAsync(http);

        // Two tabs/contexts presenting the same pre-rotation cookie at once.
        var responses = await Task.WhenAll(RefreshAsync(http, cookieA), RefreshAsync(http, cookieA));
        responses.Should().OnlyContain(r => r.StatusCode == HttpStatusCode.OK);
        var winners = responses.Select(RefreshCookieOrNull).Where(c => c is not null).Cast<string>().ToList();
        winners.Should().ContainSingle("only the winning refresh rotates the cookie; the duplicate must not write one");
        var cookieB = winners[0];
        cookieB.Should().NotBe(cookieA);
        (await ActiveFamilyTokensAsync(cookieB)).Should().Be(1);

        // Immediate sequential duplicate of the old cookie is still benign inside the grace
        // window: access token only, no new cookie, no orphan branch.
        var duplicate = await RefreshAsync(http, cookieA);
        duplicate.StatusCode.Should().Be(HttpStatusCode.OK);
        RefreshCookieOrNull(duplicate).Should().BeNull();
        (await ActiveFamilyTokensAsync(cookieB)).Should().Be(1);

        // The session is alive: the successor cookie refreshes normally.
        var next = await RefreshAsync(http, cookieB);
        next.StatusCode.Should().Be(HttpStatusCode.OK);
        var cookieC = RefreshCookieOrNull(next);
        cookieC.Should().NotBeNullOrWhiteSpace().And.NotBe(cookieB);
        (await ActiveFamilyTokensAsync(cookieC!)).Should().Be(1);

        // After logout, replaying an old cookie inside the grace window must not resurrect it.
        (await LogoutAsync(http, cookieC!)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await RefreshAsync(http, cookieA)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await RefreshAsync(http, cookieC!)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [IntegrationFact]
    public async Task Replay_of_rotated_cookie_outside_grace_revokes_the_family()
    {
        var http = RawClient();
        var cookieA = await LoginCookieAsync(http);
        var rotated = await RefreshAsync(http, cookieA);
        rotated.StatusCode.Should().Be(HttpStatusCode.OK);
        var cookieB = RefreshCookieOrNull(rotated);
        cookieB.Should().NotBeNullOrWhiteSpace();

        await AgeRevokedTokenAsync(cookieA, TimeSpan.FromSeconds(31));

        (await RefreshAsync(http, cookieA)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await RefreshAsync(http, cookieB!)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await ActiveFamilyTokensAsync(cookieB!)).Should().Be(0);
    }

    private HttpClient RawClient()
        => _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false, BaseAddress = new Uri("http://localhost") });

    private static async Task<string> LoginCookieAsync(HttpClient http)
    {
        var res = await http.PostAsJsonAsync("/api/v1/auth/login", new { email = "admin@local", password = "Admin123456" });
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        var cookie = RefreshCookieOrNull(res);
        cookie.Should().NotBeNullOrWhiteSpace();
        return cookie!;
    }

    private static Task<HttpResponseMessage> RefreshAsync(HttpClient http, string cookie)
        => SendWithCookieAsync(http, "/api/v1/auth/refresh", cookie);

    private static Task<HttpResponseMessage> LogoutAsync(HttpClient http, string cookie)
        => SendWithCookieAsync(http, "/api/v1/auth/logout", cookie);

    private static Task<HttpResponseMessage> SendWithCookieAsync(HttpClient http, string path, string cookie)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, path);
        req.Headers.Add("X-RS-Refresh", "1");
        req.Headers.Add("Cookie", $"rs_refresh={cookie}");
        return http.SendAsync(req);
    }

    private static string? RefreshCookieOrNull(HttpResponseMessage res)
    {
        if (!res.Headers.TryGetValues("Set-Cookie", out var values)) return null;
        var header = values.FirstOrDefault(v => v.StartsWith("rs_refresh=", StringComparison.Ordinal));
        if (header is null) return null;
        var value = header.Split(';', 2)[0]["rs_refresh=".Length..];
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static string TokenHash(string raw)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))).ToLowerInvariant();

    private async Task<int> ActiveFamilyTokensAsync(string anyFamilyCookie)
    {
        await using var conn = new NpgsqlConnection(_factory.ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "SELECT count(*) FROM refresh_tokens WHERE \"FamilyId\" = (SELECT \"FamilyId\" FROM refresh_tokens WHERE \"TokenHash\" = @hash) AND \"RevokedAtUtc\" IS NULL",
            conn);
        cmd.Parameters.AddWithValue("hash", TokenHash(anyFamilyCookie));
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private async Task AgeRevokedTokenAsync(string rawCookie, TimeSpan age)
    {
        await using var conn = new NpgsqlConnection(_factory.ConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "UPDATE refresh_tokens SET \"RevokedAtUtc\" = now() - @age WHERE \"TokenHash\" = @hash",
            conn);
        cmd.Parameters.AddWithValue("age", age);
        cmd.Parameters.AddWithValue("hash", TokenHash(rawCookie));
        (await cmd.ExecuteNonQueryAsync()).Should().Be(1);
    }

    [IntegrationFact]
    public async Task Role_permissions_are_enforced()
    {
        var cashier = await ApiClient.LoginAsync(_factory, "caja@local", "Caja123456");
        (await cashier.Get("/sales/catalog")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await cashier.Get("/reports/revenue")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await cashier.Get("/users")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await cashier.Post("/inventory", new { sku = "NOPE-1", name = "No" })).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var tech = await ApiClient.LoginAsync(_factory, "tech@local", "Tech123456");
        (await tech.Get("/sales/catalog")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await tech.Get("/orders")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [IntegrationFact]
    public async Task Anonymous_requests_are_rejected_except_public_endpoints()
    {
        var http = _factory.CreateClient();
        (await http.GetAsync("/api/v1/orders")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await http.GetAsync("/api/v1/public/orders/no-existe")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await http.GetAsync("/healthz")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
