namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Removes the association between one or more Parents Material Group and a Material Group.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DisassociateParentsMaterialGroupFromMaterialGroup
    : AppCommandBase<DisassociateParentsMaterialGroupFromMaterialGroup, DisassociateParentsMaterialGroupFromMaterialGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateParentsMaterialGroupFromMaterialGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateParentsMaterialGroupFromMaterialGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialGroupId">
        /// The primary key identifier of the Material Group.
        /// </param>
        /// <param name="parentMaterialGroupIds">
        /// List of the primary key identifiers of the parents Material Group.
        /// </param>
        public Request(Guid materialGroupId, List<Guid> parentMaterialGroupIds)
        {
            ArgumentNullException.ThrowIfNull(parentMaterialGroupIds);

            MaterialGroupId = materialGroupId;
            ParentMaterialGroupIds = parentMaterialGroupIds;
        }

        /// <summary>
        /// The primary key identifier of the Material Group.
        /// </summary>
        public Guid MaterialGroupId { get; }

        /// <summary>
        /// List of the primary key identifiers of the parents Material Group.
        /// </summary>
        public List<Guid> ParentMaterialGroupIds { get; }
    }
}
