namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the AcknowledgeEventArgs value used by Opcenter.
/// </summary>
public class AcknowledgeEventArgs
{
    /// <summary>
    /// The Opcenter ErrorCode input field.
    /// </summary>
    public int ErrorCode { get; set; }

    /// <summary>
    /// The Opcenter ErrorSource input field.
    /// </summary>
    public string? ErrorSource { get; set; }

    /// <summary>
    /// The Opcenter ErrorDescription input field.
    /// </summary>
    public string? ErrorDescription { get; set; }

    /// <summary>
    /// The Opcenter MessageHeaderEventArgs input field.
    /// </summary>
    public MessageHeaderEventArgs? MessageHeaderEventArgs { get; set; }
}
