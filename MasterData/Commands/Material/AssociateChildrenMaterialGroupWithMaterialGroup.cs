namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Associates a Material Group to a list of children Material Group.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class AssociateChildrenMaterialGroupWithMaterialGroup
    : AppCommandBase<AssociateChildrenMaterialGroupWithMaterialGroup, AssociateChildrenMaterialGroupWithMaterialGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateChildrenMaterialGroupWithMaterialGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateChildrenMaterialGroupWithMaterialGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialGroupId">
        /// The primary key identifier of the Material Group.
        /// </param>
        /// <param name="childMaterialGroupIds">
        /// List of primary key identifiers of the children Material Group to associate to the Material Group.
        /// </param>
        public Request(Guid materialGroupId, List<Guid> childMaterialGroupIds)
        {
            ArgumentNullException.ThrowIfNull(childMaterialGroupIds);

            MaterialGroupId = materialGroupId;
            ChildMaterialGroupIds = childMaterialGroupIds;
        }

        /// <summary>
        /// The primary key identifier of the Material Group.
        /// </summary>
        public Guid MaterialGroupId { get; }

        /// <summary>
        /// List of primary key identifiers of the children Material Group to associate to the Material Group.
        /// </summary>
        public List<Guid> ChildMaterialGroupIds { get; }
    }
}
