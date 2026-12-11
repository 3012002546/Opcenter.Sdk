using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace Opcenter.Sdk.Umc;

/// <summary>
/// Reads the UMC directory using an independent Service Layer session.
/// </summary>
public sealed class UmcClient : IDisposable
{
    private const string ServiceLayerPath = "/UMC/slwapi/";
    private const string LoginPath = "login";
    private const string LoginUserField = "user";
    private const string LoginPasswordField = "password";
    private const string ResultField = "result";

    private static readonly ReadEndpoint<UmcIdentity> IdentityEndpoint = new("identity", "user");
    private static readonly ReadEndpoint<IReadOnlyList<UmcUser>> UsersEndpoint = new("users", "users");
    private static readonly ReadEndpoint<UmcUser> UserEndpoint = new(UsersEndpoint.Path, UsersEndpoint.ResponseField);
    private static readonly ReadEndpoint<IReadOnlyList<UmcGroup>> GroupsEndpoint = new("groups", "groups");
    private static readonly ReadEndpoint<UmcGroup> GroupEndpoint = new(GroupsEndpoint.Path, "group");

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    private UmcClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Signs in to the UMC Service Layer on the server set by <see cref="OpcenterSdk.Configure"/>.
    /// </summary>
    /// <param name="username">
    /// The UMC user name.
    /// </param>
    /// <param name="password">
    /// The UMC password.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancels the sign-in request.
    /// </param>
    public static async Task<UmcClient> ConnectAsync(
        string username, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Specify the UMC user name.", nameof(username));
        }

        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Specify the UMC password.", nameof(password));
        }

        var baseAddress = new Uri(OpcenterSdk.ApplicationRoot, ServiceLayerPath);
        var handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        };
        var client = new UmcClient(new HttpClient(handler) { BaseAddress = baseAddress });
        try
        {
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                [LoginUserField] = username,
                [LoginPasswordField] = password
            });
            await client.PostAsync(LoginPath, content, cancellationToken).ConfigureAwait(false);
            if (handler.CookieContainer.GetCookies(new Uri(baseAddress, IdentityEndpoint.Path)).Count == 0)
            {
                throw new JsonException("The UMC login response did not establish a session cookie.");
            }

            return client;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Gets the identity associated with the current UMC session.
    /// </summary>
    public Task<UmcIdentity> GetIdentityAsync(CancellationToken cancellationToken = default)
    {
        return ReadAsync(IdentityEndpoint, cancellationToken);
    }

    /// <summary>
    /// Lists UMC directory users.
    /// </summary>
    public Task<IReadOnlyList<UmcUser>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        return ReadAsync(UsersEndpoint, cancellationToken);
    }

    /// <summary>
    /// Gets details for the specified numeric UMC user ID.
    /// </summary>
    public Task<UmcUser> GetUserAsync(int id, CancellationToken cancellationToken = default)
    {
        return ReadAsync(UserEndpoint, id, cancellationToken);
    }

    /// <summary>
    /// Lists UMC directory groups.
    /// </summary>
    public Task<IReadOnlyList<UmcGroup>> GetGroupsAsync(CancellationToken cancellationToken = default)
    {
        return ReadAsync(GroupsEndpoint, cancellationToken);
    }

    /// <summary>
    /// Gets details and members for the specified numeric UMC group ID.
    /// </summary>
    public Task<UmcGroup> GetGroupAsync(int id, CancellationToken cancellationToken = default)
    {
        return ReadAsync(GroupEndpoint, id, cancellationToken);
    }

    /// <summary>
    /// Releases the HTTP client and its session cookies.
    /// </summary>
    public void Dispose()
    {
        _httpClient.Dispose();
    }

    private Task<T> ReadAsync<T>(ReadEndpoint<T> endpoint, int id, CancellationToken cancellationToken)
        where T : class
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Specify a positive UMC ID.");
        }

        var path = endpoint.Path + "/" + id.ToString(CultureInfo.InvariantCulture);
        return ReadAsync(endpoint with { Path = path }, cancellationToken);
    }

    private async Task<T> ReadAsync<T>(ReadEndpoint<T> endpoint, CancellationToken cancellationToken)
        where T : class
    {
        var payload = await PostAsync(endpoint.Path, null, cancellationToken).ConfigureAwait(false);
        if (payload.TryGetProperty(endpoint.ResponseField, out var data) && data.Deserialize<T>(JsonOptions) is { } result)
        {
            return result;
        }

        throw new JsonException($"The UMC response did not contain '{endpoint.ResponseField}'.");
    }

    private async Task<JsonElement> PostAsync(string path, HttpContent? content, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsync(path, content, cancellationToken).ConfigureAwait(false);
        JsonElement payload;
        try
        {
            payload = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException) when (!response.IsSuccessStatusCode)
        {
            throw new UmcRequestException(response.StatusCode, null);
        }

        var resultCode = ReadResultCode(payload);
        if (!response.IsSuccessStatusCode || resultCode is not (null or 0))
        {
            throw new UmcRequestException(response.StatusCode, resultCode);
        }

        if (resultCode is null)
        {
            throw new JsonException($"The UMC response did not contain an integer '{ResultField}' code.");
        }

        return payload;
    }

    private static int? ReadResultCode(JsonElement payload)
    {
        return payload.ValueKind == JsonValueKind.Object
            && payload.TryGetProperty(ResultField, out var result)
            && result.ValueKind == JsonValueKind.Number
            && result.TryGetInt32(out var code)
            ? code
            : null;
    }

    private readonly record struct ReadEndpoint<T>(string Path, string ResponseField) where T : class;
}
