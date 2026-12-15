namespace Opcenter.Sdk.Librarys.BPF_MS.Entities;

/// <summary>
/// This is a template to create Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class ProcessTemplate : Entity<ProcessTemplate>
{
    /// <summary>
    /// The natural key identifier of the Process Template. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Process Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Process Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the Template is set as default. The Default template is used whenever a template is not
    /// specified. Default: false
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// Flag indicating if the Template has been created by the system. If set to true, the Template cannot be
    /// deleted. Default: false
    /// </summary>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// The Opcenter ProcessTemplateParameters field.
    /// </summary>
    public List<ProcessTemplateParameter>? ProcessTemplateParameters { get; set; }
}
