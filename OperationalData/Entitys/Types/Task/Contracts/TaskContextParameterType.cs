using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.Task.Contracts;

/// <summary>
/// Set of parameters containing information regarding the Task Context Type in terms of the related Task
/// entity.
/// </summary>
public class TaskContextParameterType
{
    /// <summary>
    /// Identifier of the Task Context Type.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Natural identifier of the Task Context Type. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// List of UserFields with NId and Value.
    /// </summary>
    public List<UserFieldValueParameterType>? UserFields { get; set; }
}
