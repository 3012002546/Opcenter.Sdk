namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Defines a reference to a Process Definition with execution type flag
/// </summary>
public class ProcessDefinitionRefParameterType
{
    /// <summary>
    /// The natural key identifier of the Process Definition. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the Process Definition. Maximum length: 128.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// If true, this flag means that the Process Definition is manually executed
    /// </summary>
    public bool? ManualExecution { get; set; }
}
