using ATN_MS = Opcenter.Sdk.Librarys.ATN_MS.Entities;
using EQU_OP = Opcenter.Sdk.Librarys.EQU_OP.Entities;
using IN_MSG_OP = Opcenter.Sdk.Librarys.IN_MSG_OP.Entities;
using OPCUAConnect_OP = Opcenter.Sdk.Librarys.OPCUAConnect_OP.Entities;
using UDM_OP = Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the OPCUAHandshakeForPR App.
/// </summary>
public static class OPCUAHandshakeForPRApp
{
    /// <summary>
    /// Queries the AutomationNodeInstance entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeInstance> AutomationNodeInstances { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(ATN_MS.AutomationNodeInstance));

    /// <summary>
    /// Queries the AutomationNodeType entity set.
    /// </summary>
    public static ODataEntitySet<ATN_MS.AutomationNodeType> AutomationNodeTypes { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(ATN_MS.AutomationNodeType));

    /// <summary>
    /// Queries the Equipment entity set.
    /// </summary>
    public static ODataEntitySet<EQU_OP.Equipment> Equipments { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(EQU_OP.Equipment));

    /// <summary>
    /// Queries the EquipmentToAutomationNode entity set.
    /// </summary>
    public static ODataEntitySet<OPCUAConnect_OP.EquipmentToAutomationNode> EquipmentToAutomationNodes { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(OPCUAConnect_OP.EquipmentToAutomationNode));

    /// <summary>
    /// Queries the MsgQueueDictionary entity set.
    /// </summary>
    public static ODataEntitySet<IN_MSG_OP.MsgQueueDictionary> MsgQueueDictionaries { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(IN_MSG_OP.MsgQueueDictionary));

    /// <summary>
    /// Queries the MsgQueue entity set.
    /// </summary>
    public static ODataEntitySet<IN_MSG_OP.MsgQueue> MsgQueues { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(IN_MSG_OP.MsgQueue));

    /// <summary>
    /// Queries the OutMsgQueue entity set.
    /// </summary>
    public static ODataEntitySet<IN_MSG_OP.OutMsgQueue> OutMsgQueues { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(IN_MSG_OP.OutMsgQueue));

    /// <summary>
    /// Queries the WorkOrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperation> WorkOrderOperations { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(UDM_OP.WorkOrderOperation));

    /// <summary>
    /// Queries the WorkOrder entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrder> WorkOrders { get; } = new(OpcenterApps.OPCUAHandshakeForPR, nameof(UDM_OP.WorkOrder));
}
