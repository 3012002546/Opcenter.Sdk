namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Removes the association between one or more Material Groups and a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DisassociateMaterialGroupsFromMaterial
    : AppCommandBase<DisassociateMaterialGroupsFromMaterial, DisassociateMaterialGroupsFromMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateMaterialGroupsFromMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateMaterialGroupsFromMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialId">
        /// The primary key identifier of the Material.
        /// </param>
        /// <param name="materialGroupIds">
        /// List of the primary key identifiers of the Material Group.
        /// </param>
        public Request(Guid materialId, List<Guid> materialGroupIds)
        {
            ArgumentNullException.ThrowIfNull(materialGroupIds);

            MaterialId = materialId;
            MaterialGroupIds = materialGroupIds;
        }

        /// <summary>
        /// The primary key identifier of the Material.
        /// </summary>
        public Guid MaterialId { get; }

        /// <summary>
        /// List of the primary key identifiers of the Material Group.
        /// </summary>
        public List<Guid> MaterialGroupIds { get; }
    }
}
