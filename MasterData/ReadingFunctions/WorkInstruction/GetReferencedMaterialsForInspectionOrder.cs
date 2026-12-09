namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Gets referenced Materials for Inspection Order.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetReferencedMaterialsForInspectionOrder
    : ReadingFunctionBase<GetReferencedMaterialsForInspectionOrder, GetReferencedMaterialsForInspectionOrder.Request, GetReferencedMaterialsForInspectionOrder.Response>
{
    private GetReferencedMaterialsForInspectionOrder()
    {
    }

    /// <summary>
    /// Input parameters for GetReferencedMaterialsForInspectionOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Identifier for Bill of Quality.
        /// </summary>
        public Guid? BoQId { get; init; }
    }

    /// <summary>
    /// One record returned by GetReferencedMaterialsForInspectionOrder.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Natural Identifier for Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// Revision of Material. Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }
    }
}
