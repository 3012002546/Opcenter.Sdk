using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts;

/// <summary>
/// Represents a task parameter.
/// </summary>
public class TaskDefinitionParameterParameterType
{
    /// <summary>
    /// Defines if at runtime the value of the parameter can be modified or not.
    /// </summary>
    public bool IsReadOnly { get; set; }

    /// <summary>
    /// The natural key identifier of the Task Definition. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Indicates if the parameter is one of the following: 0 = input/output, 1 = input, 2 = output
    /// </summary>
    public TaskDefinitionParameterDirections Direction { get; set; }

    /// <summary>
    /// The value of the Parameter. Maximum length: 512
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The type of the Parameter.
    /// </summary>
    public SupportedTypes ParameterType { get; set; }

    /// <summary>
    /// The Unit of Measure of the parameter when it represents a quantity. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }
}
