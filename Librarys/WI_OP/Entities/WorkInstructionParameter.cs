using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.UDM_RF;

namespace Opcenter.Sdk.Librarys.WI_OP.Entities;

/// <summary>
/// Defines the properties of a Work Instruction.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WorkInstructionParameter : Entity<WorkInstructionParameter>
{
    /// <summary>
    /// The natural key identifier of the parameter. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the parameter. Maximum length: 255
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The UoM of the parameter when it represents a quantity. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WorkInstruction? WorkInstruction { get; set; }

    /// <summary>
    /// Defines if at runtime the value of the parameter can be modified or not. Default: false
    /// </summary>
    public bool? IsReadOnly { get; set; }

    /// <summary>
    /// Indicates the parameter direction. The possible values are: 0 = input/output 1 = input 2 = output
    /// Default: Input_Output
    /// </summary>
    public global::Opcenter.Sdk.Librarys.WI_MS.Reading.WorkInstructionDefinitionParameterDirection? Direction { get; set; }

    /// <summary>
    /// The type of the parameter.
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by WorkInstruction.
    /// </summary>
    public Guid? WorkInstruction_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related WorkInstruction used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? WorkInstruction_IsDeleted { get; set; }
}
