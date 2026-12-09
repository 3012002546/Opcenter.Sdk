namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Associates a Bill of Materials Item to a Material Group.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class AssociateBillOfMaterialsItemWithMaterialGroup
    : AppCommandBase<AssociateBillOfMaterialsItemWithMaterialGroup, AssociateBillOfMaterialsItemWithMaterialGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateBillOfMaterialsItemWithMaterialGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateBillOfMaterialsItemWithMaterialGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials Item.
        /// </param>
        /// <param name="materialGroupId">
        /// The primary key identifier of the Material Group.
        /// </param>
        public Request(Guid id, Guid materialGroupId)
        {
            Id = id;
            MaterialGroupId = materialGroupId;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials Item.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The primary key identifier of the Material Group.
        /// </summary>
        public Guid MaterialGroupId { get; }
    }
}
