namespace Opcenter.Sdk.Librarys.ES_MS.Entities;

/// <summary>
/// The Electronic Signature Scenario containing the list of signatures defined in SignatureConfiguration
/// entity.
/// </summary>
[OpcenterApp(OpcenterApps.AuditTrail)]
public class ScenarioConfiguration : Entity<ScenarioConfiguration>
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
    /// The name of the ES scenario configuration.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the ES scenario configuration.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the ScenarioConfiguration. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Allows the user to sign a scenario as a specific user and as member of different roles. Default: false
    /// </summary>
    public bool? MultipleSignaturesFromSameUser { get; set; }

    /// <summary>
    /// For feature versions, to support the order-based mode. Default: Unordered
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ES_MS.Reading.ValidationPolicyEnum? ValidationPolicy { get; set; }

    /// <summary>
    /// The Opcenter SignatureConfigurations field.
    /// </summary>
    [PublishedIn(OpcenterApps.AuditTrail, OpcenterApps.WorkInstruction)]
    public List<SignatureConfiguration>? SignatureConfigurations { get; set; }
}
