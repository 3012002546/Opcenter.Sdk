namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Associates one or more Material Groups to a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class AssociateMaterialGroupsWithMaterial
    : AppCommandBase<AssociateMaterialGroupsWithMaterial, AssociateMaterialGroupsWithMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateMaterialGroupsWithMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateMaterialGroupsWithMaterial.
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
        /// List of the primary key identifiers of the Material Groups to associate to the Material.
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
        /// List of the primary key identifiers of the Material Groups to associate to the Material.
        /// </summary>
        public List<Guid> MaterialGroupIds { get; }
    }
}
