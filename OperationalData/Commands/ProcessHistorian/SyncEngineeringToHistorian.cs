namespace Opcenter.Sdk.OperationalData.Commands.ProcessHistorian;

/// <summary>
/// Synchronize the Equipment model al plant model level with WinCC OA. For future use.
/// </summary>
[OpcenterApp(OpcenterApps.ProcessHistorian)]
public sealed class SyncEngineeringToHistorian
    : AppCommandBase<SyncEngineeringToHistorian, SyncEngineeringToHistorian.Request, SyncEngineeringToHistorian.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SyncEngineeringToHistorian(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SyncEngineeringToHistorian.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by SyncEngineeringToHistorian.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Error code returned from WinCC OA
        /// </summary>
        public int? ErrorCode { get; init; }

        /// <summary>
        /// Error Message returned from WinCC OA Maximum length: 1024
        /// </summary>
        public string? ErrorMessage { get; init; }
    }
}
