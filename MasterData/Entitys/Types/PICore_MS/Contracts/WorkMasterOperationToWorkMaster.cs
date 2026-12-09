namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this parameter type when you define a Work Master Operation as Work Master.
/// </summary>
public class WorkMasterOperationToWorkMaster
{
    /// <summary>
    /// The natural key identifier of the Work Master Operation. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Work Master Operation. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Work Master Operation. Maximum length: 512.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Specifies in what order the Work Master is assigned to the Work Master.
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// TRUE if you want the Work Order Operation, which is the runtime instance of the Work Master Operation,
    /// to take part in an automatic mechanism for status propagation in the context of the Work Order. FALSE
    /// otherwise.
    /// </summary>
    public bool? IsInExecutionPropagation { get; set; }

    /// <summary>
    /// The natural key identifier of the Work Master, which is associated to the parent Work Master. Maximum
    /// length: 255
    /// </summary>
    public string WorkMasterNId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the Work Master, which is associated to the parent Work Master. If this field is
    /// empty, the current revision of the Work Master is used. Maximum length: 128.
    /// </summary>
    public string? WorkMasterRevision { get; set; }

    /// <summary>
    /// The estimated duration (in minutes) of the Work Master Operation.
    /// </summary>
    public int? EstimatedDuration { get; set; }
}
