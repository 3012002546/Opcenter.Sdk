using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PIMaterial;

/// <summary>
/// Updates extended process Properties of the given Material. If the relative ProcessAdditionalProperties
/// Facet does not exists, the command adds the Facet and assign the values passed to the command. The command
/// checks:
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_UpdateMaterialProcessAdditionalProperties
    : AppCommandBase<PIMaterial_UpdateMaterialProcessAdditionalProperties, PIMaterial_UpdateMaterialProcessAdditionalProperties.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_UpdateMaterialProcessAdditionalProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_UpdateMaterialProcessAdditionalProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// A percentage value, related to the Material Quantity, that defines margins of acceptance related
        /// to the Material usage.
        /// </summary>
        public decimal? Tolerance { get; init; }

        /// <summary>
        /// A decimal value representing a measure of how dense is the Material.
        /// </summary>
        public decimal? Density { get; init; }

        /// <summary>
        /// A percentage value representing a measure of the Material activity when being used.
        /// </summary>
        public decimal? Potency { get; init; }

        /// <summary>
        /// A decimal value that specifies the validity duration of the Material.
        /// </summary>
        public QuantityParameterType? Validity { get; init; }

        /// <summary>
        /// A decimal value defining the lapse of time during which a Material sample can be used.
        /// </summary>
        public QuantityParameterType? UseBefore { get; init; }

        /// <summary>
        /// TRUE to label the Material as always available, when scheduling a Work Order Operation based on
        /// required Materials availability. FALSE, otherwise.
        /// </summary>
        public bool? InfiniteCapacity { get; init; }
    }
}
