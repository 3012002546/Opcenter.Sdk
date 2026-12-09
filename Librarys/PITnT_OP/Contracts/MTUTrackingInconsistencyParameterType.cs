namespace Opcenter.Sdk.Librarys.PITnT_OP.Contracts;

/// <summary>
/// Represents the MTUTrackingInconsistencyParameterType value used by Opcenter.
/// </summary>
public class MTUTrackingInconsistencyParameterType
{
    /// <summary>
    /// The Opcenter Code input field. Maximum length: 255.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Message input field. Maximum length: 255.
    /// </summary>
    public string? Message { get; set; }
}
