namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Associates an Equipment Group Configuration to a list of parents Equipment Group Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class AssociateParentsEquipmentGroupConfWithEquipmentGroupConf
    : AppCommandBase<AssociateParentsEquipmentGroupConfWithEquipmentGroupConf, AssociateParentsEquipmentGroupConfWithEquipmentGroupConf.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateParentsEquipmentGroupConfWithEquipmentGroupConf(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateParentsEquipmentGroupConfWithEquipmentGroupConf.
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
        /// List of primary key identifiers of the parents Equipment Group Configuration to associate to the
        /// Equipment Group Configuration.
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
        /// List of primary key identifiers of the parents Equipment Group Configuration to associate to the
        /// Equipment Group Configuration.
        /// </summary>
        public List<Guid> ParentEquipmentGroupConfIds { get; }
    }
}
