namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Removes the association between one or more children Material Group and a Material Group.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DisassociateChildrenMaterialGroupFromMaterialGroup
    : AppCommandBase<DisassociateChildrenMaterialGroupFromMaterialGroup, DisassociateChildrenMaterialGroupFromMaterialGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateChildrenMaterialGroupFromMaterialGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateChildrenMaterialGroupFromMaterialGroup.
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
        /// List of the primary key identifiers of the children Material Group.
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
        /// List of the primary key identifiers of the children Material Group.
        /// </summary>
        public List<Guid> ChildMaterialGroupIds { get; }
    }
}
