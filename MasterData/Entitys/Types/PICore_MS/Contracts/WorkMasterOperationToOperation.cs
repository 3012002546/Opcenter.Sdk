namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this parameter type when you define a Work Master Operation as Operation.
/// </summary>
public class WorkMasterOperationToOperation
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
    /// TRUE if you want the Work Order Operation, which is the runtime instance of the Work Master Operation,
    /// to take part in an automatic mechanism for status propagation in the context of the Work Order. FALSE
    /// otherwise.
    /// </summary>
    public bool IsInExecutionPropagation { get; set; }

    /// <summary>
    /// Specifies in what order the Operation is assigned to the Work Master.
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// The natural key identifier of the Operation, which is associated to the parent Work Master. Maximum
    /// length: 255
    /// </summary>
    public string? OperationNId { get; set; }

    /// <summary>
    /// The revision of the Operation, which is associated to the parent Work Master. If this field is empty,
    /// the current revision of the Operation is used. Maximum length: 128.
    /// </summary>
    public string? OperationRevision { get; set; }

    /// <summary>
    /// TRUE if you want the Operation Specifications, linked to the Work Master, to be available at runtime
    /// in order to be used as Requirements of a Work Order Operation. FALSE otherwise.
    /// </summary>
    public bool AvailableAtRuntime { get; set; }

    /// <summary>
    /// TRUE if you want the Work Order Operation, which is the runtime instance of the Work Master Operation,
    /// to be planned by an APS in the context of the Work Order. FALSE otherwise.
    /// </summary>
    public bool? IsPlannable { get; set; }

    /// <summary>
    /// The estimated duration (in minutes) of the Work Master Operation.
    /// </summary>
    public int? EstimatedDuration { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? StatMachineNId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }
}
