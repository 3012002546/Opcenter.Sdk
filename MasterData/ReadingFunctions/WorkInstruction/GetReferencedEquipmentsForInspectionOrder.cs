namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Gets referenced Equipments for Inspection Order.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetReferencedEquipmentsForInspectionOrder
    : ReadingFunctionBase<GetReferencedEquipmentsForInspectionOrder, GetReferencedEquipmentsForInspectionOrder.Request, GetReferencedEquipmentsForInspectionOrder.Response>
{
    private GetReferencedEquipmentsForInspectionOrder()
    {
    }

    /// <summary>
    /// Input parameters for GetReferencedEquipmentsForInspectionOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Identifier for Bill of Quality.
        /// </summary>
        public Guid? BoQId { get; init; }
    }

    /// <summary>
    /// One record returned by GetReferencedEquipmentsForInspectionOrder.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Natural Identifier for Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// Revision of Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentRevision { get; init; }
    }
}
