using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.WI_MS.Entities;

/// <summary>
/// Defines the structure of an input/output parameter for a set of Work Instruction templates.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstructionTemplateParameter : Entity<WorkInstructionTemplateParameter>
{
    /// <summary>
    /// The natural key identifier of the Work Instruction Template Parameter. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Work Instruction Template Parameter. Maximum length: 255
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The UoM of the parameter when it represents a quantity. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkInstructionTemplate? WorkInstructionTemplate { get; set; }

    /// <summary>
    /// Indicates the parameter direction. The possible values are: 0 = input/output 1 = input 2 = output
    /// </summary>
    public global::Opcenter.Sdk.Librarys.WI_MS.Reading.WorkInstructionDefinitionParameterDirection? Direction { get; set; }

    /// <summary>
    /// Defines if at runtime the value of the parameter can be modified (False) or not (True).
    /// </summary>
    public bool? IsReadOnly { get; set; }

    /// <summary>
    /// The type of the Work Instruction Template Parameter.
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkInstructionTemplate.
    /// </summary>
    public Guid? WorkInstructionTemplate_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkInstructionTemplate used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkInstructionTemplate_IsDeleted { get; set; }
}
