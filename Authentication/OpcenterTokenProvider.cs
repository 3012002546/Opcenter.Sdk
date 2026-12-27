using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

internal sealed class OpcenterTokenProvider
{
    private const int DefaultTokenLifetimeSeconds = 500;

    private readonly HttpClient _httpClient;
    private readonly Uri _endpoint;
    private readonly string _username;
    private readonly string _password;
    private readonly AuthenticationHeaderValue _tokenAuthorization;
    private readonly SemaphoreSlim _tokenLock = new(1, 1);
    private AccessToken? _current;

    internal OpcenterTokenProvider(HttpClient httpClient, Uri applicationRoot, string username, string password)
    {
        ArgumentNullException.ThrowIfNull(username);
        ArgumentNullException.ThrowIfNull(password);

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Specify the Opcenter username.", nameof(username));
        }

        if (password.Length == 0)
        {
            throw new ArgumentException("Specify the Opcenter password.", nameof(password));
        }

        _httpClient = httpClient;
        _endpoint = new Uri(applicationRoot, "/sit-auth/OAuth/Token");
        _username = username;
        _password = password;
        _tokenAuthorization = ReadClientAuthorization(httpClient) ?? CreateBasicAuthorization($"{username}:{password}");
    }

    internal async Task<AccessToken> GetTokenAsync(CancellationToken cancellationToken)
    {
        var cached = Volatile.Read(ref _current);
        if (cached is not null && cached.RenewAfter > DateTimeOffset.UtcNow)
        {
            return cached;
        }

        await _tokenLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            cached = Volatile.Read(ref _current);
            if (cached is not null && cached.RenewAfter > DateTimeOffset.UtcNow)
            {
                return cached;
            }

            var token = await RequestTokenAsync(cancellationToken).ConfigureAwait(false);
            Volatile.Write(ref _current, token);
            return token;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    internal void Invalidate(AccessToken token)
    {
        Interlocked.CompareExchange(ref _current, null, token);
    }

    private async Task<AccessToken> RequestTokenAsync(CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["scope"] = "global",
                ["username"] = _username,
                ["password"] = _password
            })
        };
        request.Headers.Authorization = _tokenAuthorization;

        var requestedAt = DateTimeOffset.UtcNow;
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var message = $"Opcenter token request failed with HTTP {(int)response.StatusCode}.";
#if NETSTANDARD2_0
            throw new HttpRequestException(message) { Data = { ["StatusCode"] = response.StatusCode, ["Opcenter.Token"] = true } };
#else
            throw new HttpRequestException(message, null, response.StatusCode) { Data = { ["Opcenter.Token"] = true } };
#endif
        }

        var token = await OpcenterSdk.GetResponseContent(response).ReadFromJsonAsync<TokenResult>(cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        if (token is null || string.IsNullOrWhiteSpace(token.Value))
        {
            throw new JsonException("The Opcenter token endpoint did not return an access_token.");
        }

        var validSeconds = token.ExpiresIn ?? DefaultTokenLifetimeSeconds;
        var renewAfter = validSeconds > 0
            ? requestedAt.AddSeconds(validSeconds - Math.Min(30, validSeconds / 10.0))
            : requestedAt;
        return new AccessToken(token.Value!, renewAfter);
    }

    private static AuthenticationHeaderValue? ReadClientAuthorization(HttpClient httpClient)
    {
        var header = httpClient.DefaultRequestHeaders.Authorization;
        if (header is not null && string.Equals(header.Scheme, "Basic", StringComparison.OrdinalIgnoreCase))
        {
            return header;
        }

        var clientId = Environment.GetEnvironmentVariable("OPCENTER_OAUTH_CLIENT_ID");
        var clientSecret = Environment.GetEnvironmentVariable("OPCENTER_OAUTH_CLIENT_SECRET");
        if (string.IsNullOrEmpty(clientId) && string.IsNullOrEmpty(clientSecret))
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrEmpty(clientSecret))
        {
            throw new InvalidOperationException("Configure both OPCENTER_OAUTH_CLIENT_ID and OPCENTER_OAUTH_CLIENT_SECRET for OAuth client authentication.");
        }

        var credential = $"{WebUtility.UrlEncode(clientId)}:{WebUtility.UrlEncode(clientSecret)}";
        return CreateBasicAuthorization(credential);
    }

    private static AuthenticationHeaderValue CreateBasicAuthorization(string credential)
    {
        return new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(credential)));
    }

    internal sealed class AccessToken
    {
        internal AccessToken(string value, DateTimeOffset renewAfter)
        {
            Header = new AuthenticationHeaderValue("Bearer", value);
            RenewAfter = renewAfter;
        }

        internal AuthenticationHeaderValue Header { get; }

        internal DateTimeOffset RenewAfter { get; }
    }

    private sealed class TokenResult
    {
        [JsonPropertyName("access_token")]
        public string? Value { get; init; }

        [JsonPropertyName("expires_in")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public int? ExpiresIn { get; init; }
    }
}
