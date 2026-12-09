namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the AcknowledgeEventArgs value used by Opcenter.
/// </summary>
public class AcknowledgeEventArgs
{
    /// <summary>
    /// The Opcenter MessageHeaderEventArgs input field.
    /// </summary>
    public MessageHeaderEventArgs? MessageHeaderEventArgs { get; set; }

    /// <summary>
    /// The Opcenter ErrorCode input field.
    /// </summary>
    public int ErrorCode { get; set; }

    /// <summary>
    /// The Opcenter ErrorSource input field. Maximum length: 255.
    /// </summary>
    public string? ErrorSource { get; set; }

    /// <summary>
    /// The Opcenter ErrorDescription input field.
    /// </summary>
    public string? ErrorDescription { get; set; }
}
