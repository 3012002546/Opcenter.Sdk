using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.BPFlow.Contracts;

/// <summary>
/// Contains necessary information to uniquely identify the entitiy that is related to the current token and
/// contextual information about the current execution in case of looping.
/// </summary>
public class CorrelatedEntityInfo : Entity
{
    /// <summary>
    /// The type of the Reference. Maximum length: 255
    /// </summary>
    public string? CorrelatedEntityType { get; set; }

    /// <summary>
    /// The primary key identifier of the Reference.
    /// </summary>
    public Guid CorrelatedEntityId { get; set; }

    /// <summary>
    /// The logiacal key identifier of the entity created at runtime. Maximum length: 255
    /// </summary>
    public string? CorrelatedEntityNId { get; set; }

    /// <summary>
    /// A representation of the trail that led to the Token. Maximum length: 100
    /// </summary>
    public string? RunNumber { get; set; }

    /// <summary>
    /// The iteration number during the loop action.
    /// </summary>
    public int? Iteration { get; set; }

    /// <summary>
    /// Describes a Status in terms of the related State Machine and the Status identifiers.
    /// </summary>
    public StatusTypeParameterType? StatusInfo { get; set; }

    /// <summary>
    /// The natural key identifier of the Reference. Maximum length: 255
    /// </summary>
    public string? ReferenceNId { get; set; }

    /// <summary>
    /// The last modification timestamp of the token.
    /// </summary>
    public DateTimeOffset? TokenLastUpdatedOn { get; set; }
}
