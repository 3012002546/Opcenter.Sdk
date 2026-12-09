namespace Opcenter.Sdk.OperationalData.Entitys.BPF_OP;

/// <summary>
/// FOR INTERNAL USE ONLY. A private Work Process BPMN model.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class WorkProcessModel : Entity<WorkProcessModel>
{
    /// <summary>
    /// The natural key identifier of the Process Definition. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string ProcessDefinitionNId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the Process Definition. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string ProcessDefinitionRevision { get; set; } = string.Empty;

    /// <summary>
    /// The structure of the Business Process Model.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.BPF_MS.Reading.DesignValueType_Siemens_SimaticIT_MasterData_BPF_MS_MSModel_Types? Design { get; set; }

    /// <summary>
    /// The last modification of a Process Definition. Part of the logical key in the Opcenter model.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// The Opcenter Elements field.
    /// </summary>
    public List<WorkProcessElement>? Elements { get; set; }
}
