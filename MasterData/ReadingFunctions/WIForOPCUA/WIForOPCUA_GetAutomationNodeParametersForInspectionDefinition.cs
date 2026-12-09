namespace Opcenter.Sdk.MasterData.ReadingFunctions.WIForOPCUA;

/// <summary>
/// Fetches the Automation Node Parameters for an Inspection Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WIForOPCUA)]
public sealed class WIForOPCUA_GetAutomationNodeParametersForInspectionDefinition
    : ReadingFunctionBase<WIForOPCUA_GetAutomationNodeParametersForInspectionDefinition, WIForOPCUA_GetAutomationNodeParametersForInspectionDefinition.Request, WIForOPCUA_GetAutomationNodeParametersForInspectionDefinition.Response>
{
    private WIForOPCUA_GetAutomationNodeParametersForInspectionDefinition()
    {
    }

    /// <summary>
    /// Input parameters for WIForOPCUA_GetAutomationNodeParametersForInspectionDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="characteristicRepresentationId">
        /// The identifier of the Characteristic Representation.
        /// </param>
        /// <param name="isManufacturingEquipment">
        /// A flag to check if the Equipment is a manufacturing Equipment. A True value indicates it is.
        /// </param>
        public Request(Guid characteristicRepresentationId, bool isManufacturingEquipment)
        {
            CharacteristicRepresentationId = characteristicRepresentationId;
            IsManufacturingEquipment = isManufacturingEquipment;
        }

        /// <summary>
        /// The identifier of the Characteristic Representation.
        /// </summary>
        public Guid CharacteristicRepresentationId { get; }

        /// <summary>
        /// A flag to check if the Equipment is a manufacturing Equipment. A True value indicates it is.
        /// </summary>
        public bool IsManufacturingEquipment { get; }
    }

    /// <summary>
    /// One record returned by WIForOPCUA_GetAutomationNodeParametersForInspectionDefinition.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Equipment associated with Automation Node Instance. Maximum length:
        /// 255
        /// </summary>
        public string EquipmentNId { get; init; } = string.Empty;

        /// <summary>
        /// The natural identifier of the Automation Node Instance. Maximum length: 255
        /// </summary>
        public string NodeInstanceNId { get; init; } = string.Empty;

        /// <summary>
        /// The natural identifier of the Automation Node Parameter. Maximum length: 255
        /// </summary>
        public string NodeParameterNId { get; init; } = string.Empty;

        /// <summary>
        /// The data type of the Automation Node Parameter. Maximum length: 255
        /// </summary>
        public string NodeParameterDataType { get; init; } = string.Empty;

        /// <summary>
        /// The name of the Automation Node Instance. Maximum length: 255
        /// </summary>
        public string? NodeInstanceName { get; init; }
    }
}
