using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.TSK_OP.Apps.OPCTasks;

/// <summary>
/// Defines the properties of a Task.
/// </summary>
[OpcenterApp(OpcenterApps.OPCTasks)]
public class OPCTasks_TaskParameter : Entity<OPCTasks_TaskParameter>
{
    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public OPCTasks_Task? Task { get; set; }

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
    /// Defines if at runtime the value of the parameter can be modified or not. Default: false
    /// </summary>
    public bool IsReadOnly { get; set; }

    /// <summary>
    /// Indicates if the parameter is one of the following: 0 = input/output, 1 = input, 2 = output Default:
    /// Input_Output
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Reading.TaskDefinitionParameterDirections Direction { get; set; }

    /// <summary>
    /// The type of the parameter.
    /// </summary>
    public SupportedTypes ParameterType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Task.
    /// </summary>
    public Guid? Task_Id { get; set; }
}
