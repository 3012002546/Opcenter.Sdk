namespace Opcenter.Sdk.MasterData.Entitys.PICore_MS;

/// <summary>
/// Represents association between a Process Definition and an Entity.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class ProcessDefinitionEntityAssociation : Entity<ProcessDefinitionEntityAssociation>
{
    /// <summary>
    /// The type of the associated Entity. Maximum length: 255
    /// </summary>
    public string? AssociatedType { get; set; }

    /// <summary>
    /// The natural key identifier of the associated Entity. Maximum length: 255
    /// </summary>
    public string? EntityNId { get; set; }

    /// <summary>
    /// The revision of the associated Entity.
    /// </summary>
    public string? EntityRevision { get; set; }

    /// <summary>
    /// The natural key identifier of the associated Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// The revision of the associated Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }
}
