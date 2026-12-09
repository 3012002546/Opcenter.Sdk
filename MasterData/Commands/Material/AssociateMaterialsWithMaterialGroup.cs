namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Associates a Material Group to a list of Materials.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class AssociateMaterialsWithMaterialGroup
    : AppCommandBase<AssociateMaterialsWithMaterialGroup, AssociateMaterialsWithMaterialGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateMaterialsWithMaterialGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateMaterialsWithMaterialGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialGroupId">
        /// The primary key identifier of the Material Group.
        /// </param>
        /// <param name="materialIds">
        /// List of primary key identifiers of the Materials to associate to the Material Group.
        /// </param>
        public Request(Guid materialGroupId, List<Guid> materialIds)
        {
            ArgumentNullException.ThrowIfNull(materialIds);

            MaterialGroupId = materialGroupId;
            MaterialIds = materialIds;
        }

        /// <summary>
        /// The primary key identifier of the Material Group.
        /// </summary>
        public Guid MaterialGroupId { get; }

        /// <summary>
        /// List of primary key identifiers of the Materials to associate to the Material Group.
        /// </summary>
        public List<Guid> MaterialIds { get; }
    }
}
