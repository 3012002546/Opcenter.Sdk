using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.OPCUAConnect;

/// <summary>
/// Retrieves the Automation Node Types, according to the value of the
/// HideAutomationNodeTypesAssociatedToEquipmentType value. If it is true, you retrieve all the Automation
/// Node Types defined in the system that are not associated with the Equipment Type; otherwise you retrieve
/// only those that have been associated to the Equipment Type provided in input.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect)]
public sealed class OPCUAConnect_RF_GetAutomationNodeTypes
    : ReadingFunctionBase<OPCUAConnect_RF_GetAutomationNodeTypes, OPCUAConnect_RF_GetAutomationNodeTypes.Request, OPCUAConnect_RF_GetAutomationNodeTypes.Response>
{
    private OPCUAConnect_RF_GetAutomationNodeTypes()
    {
    }

    /// <summary>
    /// Input parameters for OPCUAConnect_RF_GetAutomationNodeTypes.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentTypeNId">
        /// The natural identifier of the Equipment Type. Maximum length: 255
        /// </param>
        public Request(string equipmentTypeNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentTypeNId);

            EquipmentTypeNId = equipmentTypeNId;
        }

        /// <summary>
        /// The natural identifier of the Equipment Type. Maximum length: 255
        /// </summary>
        public string EquipmentTypeNId { get; }

        /// <summary>
        /// TRUE, if you want to retrieve all the Automation Node Types defined in the system that are not
        /// associated with the Equipment Type; FALSE if you want to retrieve only those that have been
        /// associated to the Equipment Type provided in input.
        /// </summary>
        public bool? HideAutomationNodeTypesAssociatedToEquipmentType { get; init; }
    }

    /// <summary>
    /// One record returned by OPCUAConnect_RF_GetAutomationNodeTypes.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Automation Node Type. Maximum length: 255
        /// </summary>
        public string NId { get; init; } = string.Empty;

        /// <summary>
        /// The revision of the Automation Node Type. Maximum length: 128.
        /// </summary>
        public string Revision { get; init; } = string.Empty;

        /// <summary>
        /// TRUE if the Automation Node Type Revision is the current one; FALSE otherwise.
        /// </summary>
        public bool IsCurrent { get; init; }

        /// <summary>
        /// TRUE if the Automation Node Type is locked for editing; FALSE otherwise.
        /// </summary>
        public bool IsLocked { get; init; }

        /// <summary>
        /// TRUE if the Automation Node Type has been removed, but the association with an Equipment Type
        /// still exists; FALSE otherwise.
        /// </summary>
        public bool IsDeleted { get; init; }

        /// <summary>
        /// The name assigned to the Automation Node Type. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Automation Node Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The activation status of the Automation Node Type.
        /// </summary>
        public ActivationStatusParameterType? ActivationStatus { get; init; }

        /// <summary>
        /// The status of the Automation Node Type, that is displayed at runtime. Maximum length: 255
        /// </summary>
        public string UIStatus { get; init; } = string.Empty;

        /// <summary>
        /// Specifies if the returned Automation Node Type is associated with the Equipment Type.
        /// </summary>
        public bool IsAssociatedToEquipmentType { get; init; }
    }
}
