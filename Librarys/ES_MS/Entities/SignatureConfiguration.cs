using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.ES_MS.Reading;

namespace Opcenter.Sdk.Librarys.ES_MS.Entities;

/// <summary>
/// The list of signatures associated to an Electronic Signature Scenario.
/// </summary>
[OpcenterApp(OpcenterApps.AuditTrail)]
public class SignatureConfiguration : Entity<SignatureConfiguration>
{
    /// <summary>
    /// A navigation property used to access the related entity.
    /// </summary>
    public ScenarioConfiguration? ScenarioConfiguration { get; set; }

    /// <summary>
    /// For future versions. Enables the possibility of applying a signature following a specific order.
    /// Default: 1
    /// </summary>
    public int? Sequence { get; set; }

    /// <summary>
    /// Defines either a UMC user or a Opcenter Execution Foundation role.
    /// </summary>
    public SignerValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types? Signer { get; set; }

    /// <summary>
    /// Contains the reason for which the signature will be required at runtime. Maximum length: 255
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Defines if it is mandatory to provide a comment at runtime.
    /// </summary>
    public bool? IsCommentMandatory { get; set; }

    /// <summary>
    /// One-based index identifing each signature configuration. Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public int? Index { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ScenarioConfiguration.
    /// </summary>
    public Guid? ScenarioConfiguration_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related ScenarioConfiguration used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? ScenarioConfiguration_IsDeleted { get; set; }
}
