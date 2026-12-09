namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Gets the properties of Inspection Operations linked with Bill of Quality.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetInspectionOperationsLinkedWithBoQ
    : ReadingFunctionBase<GetInspectionOperationsLinkedWithBoQ, GetInspectionOperationsLinkedWithBoQ.Request, GetInspectionOperationsLinkedWithBoQ.Response>
{
    private GetInspectionOperationsLinkedWithBoQ()
    {
    }

    /// <summary>
    /// Input parameters for GetInspectionOperationsLinkedWithBoQ.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Bill of Quality Id.
        /// </summary>
        public Guid? BoQId { get; init; }
    }

    /// <summary>
    /// One record returned by GetInspectionOperationsLinkedWithBoQ.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Represents attributes of Inspection Operation entity.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// Name of Inspection Operation. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of Inspection Operation. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Revision of Inspection Operation. Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// Whether the entity Is Current or not.
        /// </summary>
        public bool? IsCurrent { get; init; }

        /// <summary>
        /// Created date of entity.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// Last updated date of entity.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// Whether the entity is frozen or not.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// Whether the entity is Locked or not.
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// Sequence of the Inspection Operation.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// Natural Identifier of Inspection Operation. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }
    }
}
