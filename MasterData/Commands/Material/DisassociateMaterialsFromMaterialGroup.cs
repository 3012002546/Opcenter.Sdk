namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Removes the association between one or more Materials and a Material Group.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DisassociateMaterialsFromMaterialGroup
    : AppCommandBase<DisassociateMaterialsFromMaterialGroup, DisassociateMaterialsFromMaterialGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateMaterialsFromMaterialGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateMaterialsFromMaterialGroup.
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
        /// List of the primary key identifiers of the Materials.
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
        /// List of the primary key identifiers of the Materials.
        /// </summary>
        public List<Guid> MaterialIds { get; }
    }
}
