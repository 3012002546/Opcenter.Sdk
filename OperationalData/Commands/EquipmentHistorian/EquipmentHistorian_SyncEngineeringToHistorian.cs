namespace Opcenter.Sdk.OperationalData.Commands.EquipmentHistorian;

/// <summary>
/// Synchronize the Equipment model al plant model level with WinCC OA. For future use.
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentHistorian)]
public sealed class EquipmentHistorian_SyncEngineeringToHistorian
    : AppCommandBase<EquipmentHistorian_SyncEngineeringToHistorian, EquipmentHistorian_SyncEngineeringToHistorian.Request, EquipmentHistorian_SyncEngineeringToHistorian.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentHistorian_SyncEngineeringToHistorian(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentHistorian_SyncEngineeringToHistorian.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by EquipmentHistorian_SyncEngineeringToHistorian.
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
