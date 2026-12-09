namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Calls the GetReferencedMaterialsForInspectionOperation Reading Function in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetReferencedMaterialsForInspectionOperation
    : ReadingFunctionBase<GetReferencedMaterialsForInspectionOperation, GetReferencedMaterialsForInspectionOperation.Request, GetReferencedMaterialsForInspectionOperation.Response>
{
    private GetReferencedMaterialsForInspectionOperation()
    {
    }

    /// <summary>
    /// Input parameters for GetReferencedMaterialsForInspectionOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? InspectionOperationID { get; init; }
    }

    /// <summary>
    /// One record returned by GetReferencedMaterialsForInspectionOperation.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }
    }
}
