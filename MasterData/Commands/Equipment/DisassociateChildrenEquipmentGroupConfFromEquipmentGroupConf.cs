namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Removes the association between one or more children Equipment Group Configuration and an Equipment Group
/// Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DisassociateChildrenEquipmentGroupConfFromEquipmentGroupConf
    : AppCommandBase<DisassociateChildrenEquipmentGroupConfFromEquipmentGroupConf, DisassociateChildrenEquipmentGroupConfFromEquipmentGroupConf.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateChildrenEquipmentGroupConfFromEquipmentGroupConf(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateChildrenEquipmentGroupConfFromEquipmentGroupConf.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGroupConfId">
        /// The primary key identifier of the Equipment Group Configuration.
        /// </param>
        /// <param name="childEquipmentGroupConfIds">
        /// List of the primary key identifiers of the children Equipment Group Configuration.
        /// </param>
        public Request(Guid equipmentGroupConfId, List<Guid> childEquipmentGroupConfIds)
        {
            ArgumentNullException.ThrowIfNull(childEquipmentGroupConfIds);

            EquipmentGroupConfId = equipmentGroupConfId;
            ChildEquipmentGroupConfIds = childEquipmentGroupConfIds;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Group Configuration.
        /// </summary>
        public Guid EquipmentGroupConfId { get; }

        /// <summary>
        /// List of the primary key identifiers of the children Equipment Group Configuration.
        /// </summary>
        public List<Guid> ChildEquipmentGroupConfIds { get; }
    }
}
