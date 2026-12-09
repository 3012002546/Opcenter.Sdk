namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts;

/// <summary>
/// Use this parameter type to define a process definition.
/// </summary>
public class ProcessDefinitionParameterType
{
    /// <summary>
    /// The natural key identifier of the process definition. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the process defintion. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the process defintion. Maximum length: 512.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the consistency check has completed successfully and that the process definition can be
    /// instanciated.
    /// </summary>
    public bool Isexecutable { get; set; }

    /// <summary>
    /// The revision of the process defintion. Maximum length: 128.
    /// </summary>
    public string? Revision { get; set; }
}
