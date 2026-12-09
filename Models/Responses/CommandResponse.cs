using System.Text.Json;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

/// <summary>
/// The result returned by the Opcenter Service Layer when it runs a command.
/// </summary>
public class CommandResponse : OpcenterResponse
{
    /// <summary>
    /// Indicates whether the Opcenter command succeeded.
    /// </summary>
    [JsonPropertyName("Succeeded")]
    public bool Succeeded { get; init; }

    /// <summary>
    /// The business error returned by Opcenter, if one occurred.
    /// </summary>
    [JsonPropertyName("Error")]
    public ExecutionError? Error { get; init; }

    /// <summary>
    /// The execution diagnostics supplied by Opcenter, including precheck details when available.
    /// </summary>
    [JsonPropertyName("SitUafExecutionDetail")]
    public JsonElement? SitUafExecutionDetail { get; init; }
}

/// <summary>
/// Describes an Opcenter command execution error.
/// </summary>
public sealed class ExecutionError
{
    /// <summary>
    /// The numeric error code assigned by Opcenter.
    /// </summary>
    [JsonPropertyName("ErrorCode")]
    public int ErrorCode { get; init; }

    /// <summary>
    /// The error message returned by Opcenter.
    /// </summary>
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }
}
