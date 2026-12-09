namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Removes the association between one or more Parents Equipment Group Configuration and an Equipment Group
/// Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DisassociateParentsEquipmentGroupConfFromEquipmentGroupConf
    : AppCommandBase<DisassociateParentsEquipmentGroupConfFromEquipmentGroupConf, DisassociateParentsEquipmentGroupConfFromEquipmentGroupConf.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateParentsEquipmentGroupConfFromEquipmentGroupConf(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateParentsEquipmentGroupConfFromEquipmentGroupConf.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGroupConfId">
        /// The primary key identifier of the Equipment Group Configuration.
        /// </param>
        /// <param name="parentEquipmentGroupConfIds">
        /// List of the primary key identifiers of the parents Equipment Group Configuration.
        /// </param>
        public Request(Guid equipmentGroupConfId, List<Guid> parentEquipmentGroupConfIds)
        {
            ArgumentNullException.ThrowIfNull(parentEquipmentGroupConfIds);

            EquipmentGroupConfId = equipmentGroupConfId;
            ParentEquipmentGroupConfIds = parentEquipmentGroupConfIds;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Group Configuration.
        /// </summary>
        public Guid EquipmentGroupConfId { get; }

        /// <summary>
        /// List of the primary key identifiers of the parents Equipment Group Configuration.
        /// </summary>
        public List<Guid> ParentEquipmentGroupConfIds { get; }
    }
}
