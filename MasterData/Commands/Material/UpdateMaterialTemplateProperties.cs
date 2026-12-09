using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Updates Material Template Properties to a Material Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialTemplateProperties
    : AppCommandBase<UpdateMaterialTemplateProperties, UpdateMaterialTemplateProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialTemplateProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTemplateId">
        /// The primary key identifier of the Material Template.
        /// </param>
        /// <param name="materialTemplateProperties">
        /// The list of Properties to update.
        /// </param>
        public Request(
            Guid materialTemplateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> materialTemplateProperties)
        {
            ArgumentNullException.ThrowIfNull(materialTemplateProperties);

            MaterialTemplateId = materialTemplateId;
            MaterialTemplateProperties = materialTemplateProperties;
        }

        /// <summary>
        /// The primary key identifier of the Material Template.
        /// </summary>
        public Guid MaterialTemplateId { get; }

        /// <summary>
        /// The list of Properties to update.
        /// </summary>
        public List<PropertyParameterTypeUpdate> MaterialTemplateProperties { get; }
    }
}
