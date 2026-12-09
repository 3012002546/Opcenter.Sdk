using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

/// <summary>
/// Represents the ApplicationLog value used by Opcenter.
/// </summary>
public class ApplicationLog
{
    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<ParameterValueParameterType>? Parameters { get; set; }

    /// <summary>
    /// The Opcenter MessageId input field.
    /// </summary>
    public int MessageId { get; set; }
}
