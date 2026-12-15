using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.BPF_OP.Reading;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.BPF_OP.Entities;

/// <summary>
/// FOR INTERNAL USE ONLY. A private Work Process Variable.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public class WorkProcessVariable : Entity<WorkProcessVariable>
{
    /// <summary>
    /// The natural key identifier of the Work Process Variable. Maximum length: 255 Part of the logical key
    /// in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The string value or expression for the Work Process Variable. Maximum length: 512
    /// </summary>
    public string? VariableValue { get; set; }

    /// <summary>
    /// The numeric value of the Work Process Variable.
    /// </summary>
    public decimal? NumericValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkProcess? WorkProcess { get; set; }

    /// <summary>
    /// The scope of the Work Process Variable. Maximum length: 255
    /// </summary>
    public string? Scope { get; set; }

    /// <summary>
    /// The natural Id of the Context User Field. Maximum length: 255
    /// </summary>
    public string? ContextDefinitionNId { get; set; }

    /// <summary>
    /// The natural Id of the Parameter or of the Context User Field. Maximum length: 255
    /// </summary>
    public string? ShortNId { get; set; }

    /// <summary>
    /// The UoM of the variable when it represents a quantity. Maximum length: 255
    /// </summary>
    public string? UoMNId { get; set; }

    /// <summary>
    /// The data type of the Work Process Variable.
    /// </summary>
    public SupportedTypes? VariableType { get; set; }

    /// <summary>
    /// The usage of the Work Process Variable. Default: Local
    /// </summary>
    public WorkProcessVariableDirections? Direction { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkProcess.
    /// </summary>
    public Guid? WorkProcess_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkProcess used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkProcess_IsDeleted { get; set; }
}
