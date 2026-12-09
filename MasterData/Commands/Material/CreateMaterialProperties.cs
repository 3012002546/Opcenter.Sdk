using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Adds Material Properties to a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialProperties
    : AppCommandBase<CreateMaterialProperties, CreateMaterialProperties.Request, CreateMaterialProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialId">
        /// The primary key identifier of the Material.
        /// </param>
        /// <param name="materialProperties">
        /// The list of Properties to add.
        /// </param>
        public Request(
            Guid materialId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate> materialProperties)
        {
            ArgumentNullException.ThrowIfNull(materialProperties);

            MaterialId = materialId;
            MaterialProperties = materialProperties;
        }

        /// <summary>
        /// The primary key identifier of the Material.
        /// </summary>
        public Guid MaterialId { get; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<PropertyParameterTypeCreate> MaterialProperties { get; }
    }

    /// <summary>
    /// The result returned by CreateMaterialProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Material Properties.
        /// </summary>
        public List<Guid>? MaterialPropertyIds { get; init; }
    }
}
