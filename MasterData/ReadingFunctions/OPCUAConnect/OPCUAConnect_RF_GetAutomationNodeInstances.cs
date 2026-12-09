using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.OPCUAConnect;

/// <summary>
/// Retrieves the Automation Node Instances, according to the value of the
/// HideAutomationNodeInstancesAssociatedToEquipmentConfiguration value. If it is true, the data are retrieved
/// taking into account the value of FilterByEquipmentType parameter: if it is true, you retrieve all the
/// Automation Node Instances that are instances of the Automation Node Types associated with the Equipment
/// Type, starting from which the Equipment Configuration has been created; if it is false, you retrieve all
/// the Automation Nodes Instances that are available in the system. If
/// HideAutomationNodeInstancesAssociatedToEquipmentConfiguration is false, you retrieve only the Automation
/// Node Instances that have been associated to the Equipment Configuration provided in input.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect)]
public sealed class OPCUAConnect_RF_GetAutomationNodeInstances
    : ReadingFunctionBase<OPCUAConnect_RF_GetAutomationNodeInstances, OPCUAConnect_RF_GetAutomationNodeInstances.Request, OPCUAConnect_RF_GetAutomationNodeInstances.Response>
{
    private OPCUAConnect_RF_GetAutomationNodeInstances()
    {
    }

    /// <summary>
    /// Input parameters for OPCUAConnect_RF_GetAutomationNodeInstances.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationNId">
        /// The natural identifier of the Equipment Configuration. Maximum length: 255
        /// </param>
        public Request(string equipmentConfigurationNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentConfigurationNId);

            EquipmentConfigurationNId = equipmentConfigurationNId;
        }

        /// <summary>
        /// The natural identifier of the Equipment Configuration. Maximum length: 255
        /// </summary>
        public string EquipmentConfigurationNId { get; }

        /// <summary>
        /// TRUE, if you want to retrieve data taking into account the value of FilterByEquipmentType
        /// parameter: if it is true, you retrieve all the Automation Node Instances that are instances of the
        /// Automation Node Types associated with the Equipment Type, starting from which the Equipment
        /// Configuration has been created; if it is false, you retrieve all the Automation Nodes Instances
        /// that are available in the system. FALSE, if you want to retrieve only the Automation Node
        /// Instances that have been associated to the Equipment Configuration provided in input.
        /// </summary>
        public bool? HideAutomationNodeInstancesAssociatedToEquipmentConfiguration { get; init; }

        /// <summary>
        /// (This parameter is meaningful only if
        /// HideAutomationNodeInstancesAssociatedToEquipmentConfiguration is true) TRUE, if you want to
        /// retrieve all the Automation Node Instances that are instances of the Automation Node Types
        /// associated with the Equipment Type, starting from which the Equipment Configuration has been
        /// created; FALSE, if you want to retrieve all the Automation Nodes Instances that are available in
        /// the system.
        /// </summary>
        public bool? FilterByEquipmentType { get; init; }
    }

    /// <summary>
    /// One record returned by OPCUAConnect_RF_GetAutomationNodeInstances.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Automation Node Instance. Maximum length: 255
        /// </summary>
        public string NId { get; init; } = string.Empty;

        /// <summary>
        /// The Revision of the Automation Node Instance. Maximum length: 128.
        /// </summary>
        public string Revision { get; init; } = string.Empty;

        /// <summary>
        /// TRUE if the Automation Node Instance Revision is the current one; FALSE otherwise.
        /// </summary>
        public bool IsCurrent { get; init; }

        /// <summary>
        /// TRUE if the Automation Node Instance is locked for editing; FALSE otherwise.
        /// </summary>
        public bool IsLocked { get; init; }

        /// <summary>
        /// TRUE if the Automation Node Instance has been removed, but the association with an Equipment
        /// Configuration still exists; FALSE otherwise.
        /// </summary>
        public bool IsDeleted { get; init; }

        /// <summary>
        /// The name assigned to the Automation Node Instance. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Automation Node Instance. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The activation status of the Automation Node Instance.
        /// </summary>
        public ActivationStatusParameterType? ActivationStatus { get; init; }

        /// <summary>
        /// The status of the Automation Node Instance, that is displayed at runtime. Maximum length: 255
        /// </summary>
        public string UIStatus { get; init; } = string.Empty;

        /// <summary>
        /// The natural identifier of the Automation Node Type that has been used to create the Automation
        /// Node Instance. Maximum length: 255
        /// </summary>
        public string AutomationNodeTypeNId { get; init; } = string.Empty;

        /// <summary>
        /// Specifies if the returned Automation Node Instance is associated with the Equipment Configuration.
        /// </summary>
        public bool IsAssociatedToEquipmentConfiguration { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool IsAssociatedToEquipmentType { get; init; }
    }
}
