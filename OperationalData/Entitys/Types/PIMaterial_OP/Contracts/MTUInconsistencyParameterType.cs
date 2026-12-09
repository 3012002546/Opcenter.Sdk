using Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIMaterial_OP.Contracts;

/// <summary>
/// Represents the MTUInconsistencyParameterType value used by Opcenter.
/// </summary>
public class MTUInconsistencyParameterType
{
    /// <summary>
    /// The Opcenter Code input field. Maximum length: 255.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Message input field. Maximum length: 255.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<ApplicationLogParameter>? Parameters { get; set; }
}
