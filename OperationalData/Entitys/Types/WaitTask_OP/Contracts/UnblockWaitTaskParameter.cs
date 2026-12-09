namespace Opcenter.Sdk.OperationalData.Entitys.Types.WaitTask_OP.Contracts;

/// <summary>
/// Represents the UnblockWaitTaskParameter value used by Opcenter.
/// </summary>
public class UnblockWaitTaskParameter
{
    /// <summary>
    /// The Opcenter Key input field. Maximum length: 255.
    /// </summary>
    public string? Key { get; set; }

    /// <summary>
    /// The Opcenter Value_bool input field.
    /// </summary>
    public bool? Value_bool { get; set; }

    /// <summary>
    /// The Opcenter Value_string input field. Maximum length: 255.
    /// </summary>
    public string? Value_string { get; set; }

    /// <summary>
    /// The Opcenter Value_decimal input field.
    /// </summary>
    public decimal? Value_decimal { get; set; }
}
