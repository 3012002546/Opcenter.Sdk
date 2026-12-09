namespace Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Reading;

/// <summary>
/// Represents the
/// WorkProcessElementLoopCharacteristics_Siemens_SimaticIT_OperationalData_BPF_OP_OPModel_Types value used by
/// Opcenter.
/// </summary>
public class WorkProcessElementLoopCharacteristics_Siemens_SimaticIT_OperationalData_BPF_OP_OPModel_Types
{
    /// <summary>
    /// The Opcenter Maximum input field.
    /// </summary>
    public int? Maximum { get; set; }

    /// <summary>
    /// The Opcenter Condition input field.
    /// </summary>
    public string? Condition { get; set; }

    /// <summary>
    /// The Opcenter TestBefore input field.
    /// </summary>
    public bool? TestBefore { get; set; }
}
