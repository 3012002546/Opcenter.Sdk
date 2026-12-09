namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// This command will add a MaterialLotProcessAdditionalProperties Facet to all MaterialLots, to add process
/// properties.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_MigrateMaterialLotCreateAdditionalProperties
    : AppCommandBase<PIMaterial_MigrateMaterialLotCreateAdditionalProperties, PIMaterial_MigrateMaterialLotCreateAdditionalProperties.Request, PIMaterial_MigrateMaterialLotCreateAdditionalProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_MigrateMaterialLotCreateAdditionalProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_MigrateMaterialLotCreateAdditionalProperties.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by PIMaterial_MigrateMaterialLotCreateAdditionalProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The number of MaterialLots that were successfully extended.
        /// </summary>
        public int? NbProcessed { get; init; }

        /// <summary>
        /// The number of MaterialLots that failed to be extended.
        /// </summary>
        public int? NbFailed { get; init; }
    }
}
