namespace Opcenter.Sdk.OperationalData.ReadingFunctions.OPCUAConnect;

/// <summary>
/// Calls the OPCUAConnect_RF_GetAutomationNodes Reading Function in the OPCUAConnect App.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect)]
public sealed class OPCUAConnect_RF_GetAutomationNodes
    : ReadingFunctionBase<OPCUAConnect_RF_GetAutomationNodes, OPCUAConnect_RF_GetAutomationNodes.Request, OPCUAConnect_RF_GetAutomationNodes.Response>
{
    private OPCUAConnect_RF_GetAutomationNodes()
    {
    }

    /// <summary>
    /// Input parameters for OPCUAConnect_RF_GetAutomationNodes.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentNId">
        /// - Maximum length: 255
        /// </param>
        public Request(string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }
    }

    /// <summary>
    /// One record returned by OPCUAConnect_RF_GetAutomationNodes.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Automation Node. Maximum length: 255
        /// </summary>
        public string NId { get; init; } = string.Empty;

        /// <summary>
        /// The name assigned to the Automation Node. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Automation Node. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the Automation Node Type the Automation Node derives from. Maximum
        /// length: 255
        /// </summary>
        public string AutomationNodeTypeNId { get; init; } = string.Empty;
    }
}
