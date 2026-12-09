namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PIOrder;

/// <summary>
/// The reading function that populates the Order Operation Material Requirements table. Fetches the Materials
/// involved in the execution of the Order Operation and displays in the Material Requirements tab of Order
/// Operation page in runtime user interface.
/// </summary>
[OpcenterApp(OpcenterApps.PIOrder)]
public sealed class GetOrderOperationMaterialRequirements
    : ReadingFunctionBase<GetOrderOperationMaterialRequirements, GetOrderOperationMaterialRequirements.Request, GetOrderOperationMaterialRequirements.Response>
{
    private GetOrderOperationMaterialRequirements()
    {
    }

    /// <summary>
    /// Input parameters for GetOrderOperationMaterialRequirements.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// One record returned by GetOrderOperationMaterialRequirements.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The name of Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// The Revision of Material. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The quantity of the Material Requirement.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The sequence number of the Material Requirement of Order Operation.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// Classifies the Material depending on how it is used during the execution of Order Operation, for
        /// example as consumed or produced. No predefined values are provided. Maximum length: 255
        /// </summary>
        public string? Usage { get; init; }

        /// <summary>
        /// Specifies how the Material will be used during the execution of Order Operation. For example, the
        /// Material could represent either the contribution (INPUT) or the result (OUTPUT) of the Order
        /// Operation. The pre-defined values that can be assigned to this property are: INPUT and OUTPUT.
        /// Maximum length: 255
        /// </summary>
        public string? Direction { get; init; }

        /// <summary>
        /// Defines whether the Quantity of Material can be scaled. Possible values are: true, false.
        /// </summary>
        public bool? FixedQuantity { get; init; }

        /// <summary>
        /// This field is used to indicate Materials related to each other. Maximum length: 255
        /// </summary>
        public string? RequirementTag { get; init; }

        /// <summary>
        /// The GUID of Material Requirement of Order Operation.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// The date and time at which the Material Requirment of Order Operation was created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The date and time at which the Material Requirment of Order Operation was last updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// An indication that the Material Requirment of Order Operation is Frozen or not.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The GUID of Order Operation.
        /// </summary>
        public Guid? OrderOperationId { get; init; }
    }
}
