using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.TSK_MS.Apps.SearchTask;

/// <summary>
/// The definition properties of a Task. These properties will be used to fill the properties of a Task at
/// runtime.
/// </summary>
[OpcenterApp(OpcenterApps.SearchTask)]
public class SearchTask_TaskDefinitionParameter : Entity<SearchTask_TaskDefinitionParameter>
{
    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public SearchTask_TaskDefinition? TaskDefinition { get; set; }

    /// <summary>
    /// The natural key identifier of the parameter. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The value of the parameter. Maximum length: 512
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The UoM of the parameter when it represents a quantity. Maximum length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// Indicates if the parameter is one of the following: 0 = input/output, 1 = input, 2 = output Default:
    /// Input_Output
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Reading.TaskDefinitionParameterDirections Direction { get; set; }

    /// <summary>
    /// Indicates if at runtime the value of the parameter can be modified or not. Default: false
    /// </summary>
    public bool IsReadOnly { get; set; }

    /// <summary>
    /// The type of the parameter.
    /// </summary>
    public SupportedTypes ParameterType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TaskDefinition.
    /// </summary>
    public Guid? TaskDefinition_Id { get; set; }
}
