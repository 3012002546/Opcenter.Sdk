namespace Opcenter.Sdk.OperationalData.Entitys.Types.BPFlow.Contracts;

/// <summary>
/// Contains all relevant information for uniquely identify any tokens that are part of the current
/// workprocess execution.
/// </summary>
public class HistoricalTokenStructure
{
    /// <summary>
    /// The primary key identifier of the Work Process.
    /// </summary>
    public Guid WorkProcessId { get; set; }

    /// <summary>
    /// The status reached by the element token: Ready Consumed
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Contracts.TokenStatusEnum Status { get; set; }

    /// <summary>
    /// The natural key identifier of the Reference. Maximum length: 255
    /// </summary>
    public string ReferenceNId { get; set; } = string.Empty;

    /// <summary>
    /// If true, the element is a sequence flow; otherwise it is a flow element.
    /// </summary>
    public bool IsSequenceFlow { get; set; }

    /// <summary>
    /// Number of activated elements.
    /// </summary>
    public int ActivatedCount { get; set; }

    /// <summary>
    /// Number of consumed elements.
    /// </summary>
    public int ConsumedCount { get; set; }

    /// <summary>
    /// Number of elements with an error.
    /// </summary>
    public int ErrorCount { get; set; }

    /// <summary>
    /// Number of elements with a closed error.
    /// </summary>
    public int ClosedErrorCount { get; set; }

    /// <summary>
    /// The primary key identifier of the entity created at runtime.
    /// </summary>
    public Guid? CorrelatedEntityId { get; set; }

    /// <summary>
    /// The BPMN type of the Element.
    /// </summary>
    public global::Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Contracts.ElementTypeEnum? ElementType { get; set; }

    /// <summary>
    /// The last modification timestamp of the token.
    /// </summary>
    public DateTimeOffset LastUpdatedOn { get; set; }

    /// <summary>
    /// The list of information about token execution.
    /// </summary>
    public List<CorrelatedEntityInfo>? CorrelatedEntityInstances { get; set; }

    /// <summary>
    /// Last error message Maximum length: 255
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// The primary key identifier of the token of the Work Process Flow Element.
    /// </summary>
    public Guid TokenId { get; set; }

    /// <summary>
    /// The date time when the timer expires.
    /// </summary>
    public DateTimeOffset? ExpiresOn { get; set; }

    /// <summary>
    /// NOT USED. For future only.
    /// </summary>
    public DateTimeOffset? TokenLastUpdatedOn { get; set; }

    /// <summary>
    /// A representation of the trail that led to the Token. Maximum length: 255
    /// </summary>
    public string? RunNumber { get; set; }
}
