using Opcenter.Sdk.OperationalData.Entitys.Types.WorkInstruction.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Retrieves Inspection Order Operations.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetInspectionOrderOperations
    : ReadingFunctionBase<GetInspectionOrderOperations, GetInspectionOrderOperations.Request, GetInspectionOrderOperations.Response>
{
    private GetInspectionOrderOperations()
    {
    }

    /// <summary>
    /// Input parameters for GetInspectionOrderOperations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="manufacturingEquipmentNId">
        /// Natural identifier of the manufacturing piece of equipment. Maximum length: 255
        /// </param>
        public Request(string manufacturingEquipmentNId)
        {
            ArgumentNullException.ThrowIfNull(manufacturingEquipmentNId);

            ManufacturingEquipmentNId = manufacturingEquipmentNId;
        }

        /// <summary>
        /// Natural identifier of the referenced Material. Maximum length: 255
        /// </summary>
        public string? ReferencedMaterialNId { get; init; }

        /// <summary>
        /// Revision of the referenced Material. Maximum length: 255
        /// </summary>
        public string? ReferencedMaterialRevision { get; init; }

        /// <summary>
        /// Natural identifier of the manufacturing piece of equipment. Maximum length: 255
        /// </summary>
        public string ManufacturingEquipmentNId { get; }

        /// <summary>
        /// Code of the inspected Material Tracking Unit. Maximum length: 255
        /// </summary>
        public string? MTUCode { get; init; }
    }

    /// <summary>
    /// One record returned by GetInspectionOrderOperations.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Natural identifier of the retrieved Inspection Order Operation. Maximum length: 255
        /// </summary>
        public string NId { get; init; } = string.Empty;

        /// <summary>
        /// Name of the retrieved Inspection Order Operation. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the retrieved Inspection Order Operation. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Sequence of the retrieved Inspection Order Operation.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// Natural identifier of the runtime container for Quality Inspections, linked to the Inspection
        /// Operation. Maximum length: 255
        /// </summary>
        public string RuntimeCharacteristicRepresentationContainerNId { get; init; } = string.Empty;

        /// <summary>
        /// Natural identifier of the Inspection Operation. Maximum length: 255
        /// </summary>
        public string? InspectionOperationNId { get; init; }

        /// <summary>
        /// Revision of the Inspection Operation. Maximum length: 255
        /// </summary>
        public string? InspectionOperationRevision { get; init; }

        /// <summary>
        /// Natural identifier of the manufacturing piece of equipment. Maximum length: 255
        /// </summary>
        public string? ManufacturingEquipmentNId { get; init; }

        /// <summary>
        /// Natural identifier of the referenced Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// Revision of the referenced Material. Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// Code of the inspected Material Tracking Unit. Maximum length: 255
        /// </summary>
        public string? MTUCode { get; init; }

        /// <summary>
        /// Natural identifier of the Material Tracking Unit. Maximum length: 255
        /// </summary>
        public string? MTUMaterial { get; init; }

        /// <summary>
        /// Natural identifier of the Inspection Order. Maximum length: 255
        /// </summary>
        public string? InspectionOrderNId { get; init; }

        /// <summary>
        /// Name of the Inspection Order. Maximum length: 255
        /// </summary>
        public string? InspectionOrderName { get; init; }

        /// <summary>
        /// Identifier of the Inspection Order Operation.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// Identifier of the Inspection Order.
        /// </summary>
        public Guid InspectionOrderId { get; init; }

        /// <summary>
        /// Indicates whether all the mandatory executions have been completed for the Part Based Inspections
        /// linked to Inspection Order Operation.
        /// </summary>
        public bool? MandatoryExecutionCompletedForPartBased { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public List<TimeBasedInspectionStatus>? TimeBasedInspections { get; init; }

        /// <summary>
        /// Date and time creation of the Inspection Order Operation.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// Indicates whether 100% Quality Inspections are linked to Inspection Order Operation.
        /// </summary>
        public bool? Has100PercentInspections { get; init; }
    }
}
