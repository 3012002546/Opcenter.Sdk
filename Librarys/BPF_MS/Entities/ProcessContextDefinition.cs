namespace Opcenter.Sdk.Librarys.BPF_MS.Entities;

/// <summary>
/// Defines the structure of a context for a Work Process.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class ProcessContextDefinition : Entity<ProcessContextDefinition>
{
    /// <summary>
    /// The natural key identifier of the Process Context Definition. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Process Context Definition.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Process Context Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The full name of the type of the specialized Process Context Definition in the writing Model. A null
    /// value indicates that no actual instantiation will be done at runtime; it is used to pass on user field
    /// values to custom implementations (e.g. post-commands). The value
    /// 'Siemens.SimaticIT.OperationalData.BPF_OP.OPModel.WorkProcessContext' indicates that a Work Process
    /// Context will be instantiated with the user field values as instances of Work Process Context User
    /// Field. Maximum length: 255
    /// </summary>
    public string? ContextEntityType { get; set; }

    /// <summary>
    /// The Opcenter ProcessDefinitions field.
    /// </summary>
    public List<ProcessDefinition>? ProcessDefinitions { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    [PublishedIn(OpcenterApps.BPFlow)]
    public List<ProcessContextDefinitionUserField>? UserFields { get; set; }
}
