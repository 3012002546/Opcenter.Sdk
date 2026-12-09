using Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Returns all available Cultures from the system.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class GetCultures
    : AppCommandBase<GetCultures, GetCultures.Request, GetCultures.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetCultures(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetCultures.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by GetCultures.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of all available Cultures from the system.
        /// </summary>
        public List<RuntimeTag>? Culture { get; init; }
    }
}
