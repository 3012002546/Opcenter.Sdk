using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Adds Material Template Properties to a Material Template.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialTemplateProperties
    : AppCommandBase<CreateMaterialTemplateProperties, CreateMaterialTemplateProperties.Request, CreateMaterialTemplateProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialTemplateProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialTemplateProperties.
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
        /// The list of Properties to add.
        /// </param>
        public Request(
            Guid materialTemplateId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> materialTemplateProperties)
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
        /// The list of Properties to add.
        /// </summary>
        public List<PropertyParameterTypeCreate> MaterialTemplateProperties { get; }
    }

    /// <summary>
    /// The result returned by CreateMaterialTemplateProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Material Template Properties.
        /// </summary>
        public List<Guid>? MaterialTemplatePropertyIds { get; init; }
    }
}
