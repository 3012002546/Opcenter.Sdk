namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PIEquipment;

/// <summary>
/// Returns information on the production line units and their links.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public sealed class PIEquipment_RFGetProductionLineUnitsWithLinks
    : ReadingFunctionBase<PIEquipment_RFGetProductionLineUnitsWithLinks, PIEquipment_RFGetProductionLineUnitsWithLinks.Request, PIEquipment_RFGetProductionLineUnitsWithLinks.Response>
{
    private PIEquipment_RFGetProductionLineUnitsWithLinks()
    {
    }

    /// <summary>
    /// Input parameters for PIEquipment_RFGetProductionLineUnitsWithLinks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The natural identifier of the production line area. Maximum length: 255
        /// </summary>
        public string? ProductionAreaNId { get; init; }

        /// <summary>
        /// The natural identifier of the production line. Maximum length: 255
        /// </summary>
        public string? ProductionLineNId { get; init; }
    }

    /// <summary>
    /// One record returned by PIEquipment_RFGetProductionLineUnitsWithLinks.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the production line area. Maximum length: 255
        /// </summary>
        public string? ProductionAreaNId { get; init; }

        /// <summary>
        /// The natural identifier of the production line. Maximum length: 255
        /// </summary>
        public string? ProductionLineNId { get; init; }

        /// <summary>
        /// Number assigned to the units to order them.
        /// </summary>
        public int? Order { get; init; }

        /// <summary>
        /// The natural identifier of the source production unit. Maximum length: 255
        /// </summary>
        public string? Source { get; init; }

        /// <summary>
        /// The type of the source production unit (unit or group). Maximum length: 255
        /// </summary>
        public string? SourceType { get; init; }

        /// <summary>
        /// The natural identifier of the target production unit. Maximum length: 255
        /// </summary>
        public string? Target { get; init; }

        /// <summary>
        /// The type of the target production unit (unit or group). Maximum length: 255
        /// </summary>
        public string? TargetType { get; init; }
    }
}
