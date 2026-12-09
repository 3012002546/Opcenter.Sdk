namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates one or more properties of the association between a Material Requirement MTU and a Work Order
/// Operation Material Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateMaterialRequirementMTUV2
    : AppCommandBase<UpdateMaterialRequirementMTUV2, UpdateMaterialRequirementMTUV2.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialRequirementMTUV2(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialRequirementMTUV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Material Requirement MTU that has to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Material Requirement MTU that has to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Tne natural identifier of the MTU associated to the Work Order Operation Material Requirement.
        /// Maximum length: 255
        /// </summary>
        public string? MTUNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot associated to the Work Order Operation Material
        /// Requirement. Maximum length: 255
        /// </summary>
        public string? MaterialLotNId { get; init; }

        /// <summary>
        /// The quantity of Material of the MTU (or the Material Lot) associated to the Work Order Operation
        /// Material Requirement.
        /// </summary>
        public decimal? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the Unit of Measure used to express the quantity of either the MTU or
        /// the Material Lot associated to the Work Order Operation Material Requirement. Maximum length: 255
        /// </summary>
        public string? UoMNId { get; init; }
    }
}
