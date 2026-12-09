namespace Opcenter.Sdk.Librarys.UDM_OP.Entities;

/// <summary>
/// Describes an Operational Data Template
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class OperationalDataTemplate : Entity<OperationalDataTemplate>
{
    /// <summary>
    /// The natural key identifier of the Operational Data Template. Maximum length: 255 Part of the logical
    /// key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Operational Data Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Operational Data Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the Template is set as Default. The Default template is used whenever a template is not
    /// specified. Default: false
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// The natural key identifier of the State Machine, on which the Initial Status, assigned to the entity
    /// created by the template, is based. Maximum length: 255
    /// </summary>
    public string? StateMachineNId { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    [PublishedIn(OpcenterApps.SBTask, OpcenterApps.UDM)]
    public List<OperationalDataTemplateUserField>? UserFields { get; set; }
}
