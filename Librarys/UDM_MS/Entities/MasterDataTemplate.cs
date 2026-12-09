namespace Opcenter.Sdk.Librarys.UDM_MS.Entities;

/// <summary>
/// Defines the template for the Master Data Entity.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public class MasterDataTemplate : Entity<MasterDataTemplate>
{
    /// <summary>
    /// The name assigned to the Master Data Template.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Master Data Template.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Master Data Template. Maximum length: 255 Part of the logical key in
    /// the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Indicates if the Template is set as default. The Default template is used whenever a template is not
    /// specified. Default: false
    /// </summary>
    public bool? IsDefault { get; set; }

    /// <summary>
    /// The Opcenter UserFields field.
    /// </summary>
    [PublishedIn(OpcenterApps.UDM)]
    public List<MasterDataTemplateUserField>? UserFields { get; set; }
}
