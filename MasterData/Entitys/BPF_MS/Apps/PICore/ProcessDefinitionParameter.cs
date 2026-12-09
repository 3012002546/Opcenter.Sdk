using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.BPF_MS.Apps.PICore;

/// <summary>
/// Defines the structure of an input/output parameter for a set of Work Processes.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class ProcessDefinitionParameter : Entity<ProcessDefinitionParameter>
{
    /// <summary>
    /// The natural key identifier of the Process Definition Parameter. Maximum length: 255 Part of the
    /// logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the Process Definition Parameter. Maximum length: 512
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public ProcessDefinition? ProcessDefinition { get; set; }

    /// <summary>
    /// The UoM of the parameter when it represents a quantity. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// The type of the Process Definition Parameter.
    /// </summary>
    public SupportedTypes ParameterType { get; set; }

    /// <summary>
    /// Indicates if the Process Template Definition is one of the following: 0 = input/output, 1 = input, 2 =
    /// output Default: Input_Output
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Reading.TaskDefinitionParameterDirections Direction { get; set; }

    /// <summary>
    /// Indicates if at runtime the value of the Process Definition Parameter can be modified or not. Default:
    /// false
    /// </summary>
    public bool IsReadOnly { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by ProcessDefinition.
    /// </summary>
    public Guid? ProcessDefinition_Id { get; set; }
}
