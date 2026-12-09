namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Calls the GetReferencedEquipmentsForInspectionOperation Reading Function in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetReferencedEquipmentsForInspectionOperation
    : ReadingFunctionBase<GetReferencedEquipmentsForInspectionOperation, GetReferencedEquipmentsForInspectionOperation.Request, GetReferencedEquipmentsForInspectionOperation.Response>
{
    private GetReferencedEquipmentsForInspectionOperation()
    {
    }

    /// <summary>
    /// Input parameters for GetReferencedEquipmentsForInspectionOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? InspectionOperationID { get; init; }
    }

    /// <summary>
    /// One record returned by GetReferencedEquipmentsForInspectionOperation.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? EquipmentNID { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? EquipmentRevision { get; init; }
    }
}
