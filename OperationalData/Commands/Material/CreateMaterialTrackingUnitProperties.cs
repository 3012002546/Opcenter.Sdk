namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Adds Properties to a MaterialTrackingUnit.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialTrackingUnitProperties
    : AppCommandBase<CreateMaterialTrackingUnitProperties, CreateMaterialTrackingUnitProperties.Request, CreateMaterialTrackingUnitProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialTrackingUnitProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialTrackingUnitProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitId">
        /// The primary key identifier of the MaterialTrackingUnit.
        /// </param>
        /// <param name="materialTrackingUnitProperties">
        /// The list of Properties to add.
        /// </param>
        public Request(
            Guid materialTrackingUnitId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> materialTrackingUnitProperties)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitProperties);

            MaterialTrackingUnitId = materialTrackingUnitId;
            MaterialTrackingUnitProperties = materialTrackingUnitProperties;
        }

        /// <summary>
        /// The primary key identifier of the MaterialTrackingUnit.
        /// </summary>
        public Guid MaterialTrackingUnitId { get; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> MaterialTrackingUnitProperties { get; }
    }

    /// <summary>
    /// The result returned by CreateMaterialTrackingUnitProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added MaterialTrackingUnit Properties.
        /// </summary>
        public List<Guid>? MaterialTrackingUnitPropertyIds { get; init; }
    }
}
