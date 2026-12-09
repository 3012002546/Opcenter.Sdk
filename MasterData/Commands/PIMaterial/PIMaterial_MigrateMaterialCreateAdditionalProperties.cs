namespace Opcenter.Sdk.MasterData.Commands.PIMaterial;

/// <summary>
/// This command will add a ProcessAdditionalProperties Facet to all Materials, to add process properties.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_MigrateMaterialCreateAdditionalProperties
    : AppCommandBase<PIMaterial_MigrateMaterialCreateAdditionalProperties, PIMaterial_MigrateMaterialCreateAdditionalProperties.Request, PIMaterial_MigrateMaterialCreateAdditionalProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_MigrateMaterialCreateAdditionalProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_MigrateMaterialCreateAdditionalProperties.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by PIMaterial_MigrateMaterialCreateAdditionalProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The number of Materials that were successfully extended.
        /// </summary>
        public int? NbProcessed { get; init; }

        /// <summary>
        /// The number of Materials that failed to be extended.
        /// </summary>
        public int? NbFailed { get; init; }
    }
}
