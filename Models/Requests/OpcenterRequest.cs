using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

/// <summary>
/// Wraps an Opcenter command for an OData POST request.
/// </summary>
/// <typeparam name="T">
/// The command input type.
/// </typeparam>
public sealed class OpcenterRequest<T> where T : class
{
    /// <summary>
    /// Creates a request with the specified command input.
    /// </summary>
    /// <param name="command">
    /// The command input written to the OData request body.
    /// </param>
    public OpcenterRequest(T command)
    {
        ArgumentNullException.ThrowIfNull(command);
        Command = command;
    }

    /// <summary>
    /// The input passed to the published Opcenter command.
    /// </summary>
    [JsonPropertyName("command")]
    public T Command { get; }
}
