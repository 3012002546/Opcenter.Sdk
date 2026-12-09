using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Updates Material Properties to a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialProperties
    : AppCommandBase<UpdateMaterialProperties, UpdateMaterialProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialProperties.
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
        /// The list of Properties to update.
        /// </param>
        public Request(
            Guid materialId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeUpdate> materialProperties)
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
        /// The list of Properties to update.
        /// </summary>
        public List<PropertyParameterTypeUpdate> MaterialProperties { get; }
    }
}
