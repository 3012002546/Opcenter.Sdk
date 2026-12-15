using Opcenter.Sdk.Librarys.BPF_MS.Reading;

namespace Opcenter.Sdk.Librarys.BPF_MS.Entities;

/// <summary>
/// Defines the structure of a set of Work Processes, including its execution model.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class ProcessDefinition : Entity<ProcessDefinition>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool? IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Process Definition. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Process Defintion.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Process Definition.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Process Definition template. The Default template is used whenever a
    /// template is not specified. Maximum length: 255
    /// </summary>
    public string? TemplateNId { get; set; }

    /// <summary>
    /// The structure of the Business Process Model.
    /// </summary>
    public DesignValueType_Siemens_SimaticIT_MasterData_BPF_MS_MSModel_Types? Design { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public List<ProcessContextDefinition>? ProcessContextDefinitions { get; set; }

    /// <summary>
    /// Indicates if the consistency check has completed successfully and that the Process Definition can be
    /// instanciated.
    /// </summary>
    public bool? IsExecutable { get; set; }

    /// <summary>
    /// The Opcenter Parameters field.
    /// </summary>
    [PublishedIn(OpcenterApps.BPFlow, OpcenterApps.PICore)]
    public List<ProcessDefinitionParameter>? Parameters { get; set; }
}
