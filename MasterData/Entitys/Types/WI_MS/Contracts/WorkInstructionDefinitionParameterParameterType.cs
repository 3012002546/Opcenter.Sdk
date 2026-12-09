using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Contracts;

/// <summary>
/// Represents a Work Instruction Parameter.
/// </summary>
public class WorkInstructionDefinitionParameterParameterType
{
    /// <summary>
    /// Indicates the parameter direction. The possible values are: 0 = input/output 1 = input 2 = output
    /// </summary>
    public WorkInstructionDefinitionParameterDirection Direction { get; set; }

    /// <summary>
    /// Defines if at runtime the value of the parameter can be modified (False) or not (True).
    /// </summary>
    public bool IsReadOnly { get; set; }

    /// <summary>
    /// The natural key identifier of the parameter. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The type of the Parameter.
    /// </summary>
    public SupportedTypes ParameterType { get; set; }

    /// <summary>
    /// The Unit of Measure of the parameter when it represents a quantity. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// The value of the Parameter. Maximum length: 255
    /// </summary>
    public string? ParameterValue { get; set; }
}
