namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Adds Material Lot Template Properties to a Material Lot Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialLotTemplateProperties
    : AppCommandBase<CreateMaterialLotTemplateProperties, CreateMaterialLotTemplateProperties.Request, CreateMaterialLotTemplateProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialLotTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialLotTemplateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialLotTemplateId">
        /// The primary key identifier of the Material Lot Template.
        /// </param>
        /// <param name="materialLotTemplateProperties">
        /// The list of Properties to add.
        /// </param>
        public Request(
            Guid materialLotTemplateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> materialLotTemplateProperties)
        {
            ArgumentNullException.ThrowIfNull(materialLotTemplateProperties);

            MaterialLotTemplateId = materialLotTemplateId;
            MaterialLotTemplateProperties = materialLotTemplateProperties;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot Template.
        /// </summary>
        public Guid MaterialLotTemplateId { get; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> MaterialLotTemplateProperties { get; }
    }

    /// <summary>
    /// The result returned by CreateMaterialLotTemplateProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Material Lot Template Properties.
        /// </summary>
        public List<Guid>? MaterialLotTemplatePropertiesId { get; init; }
    }
}
