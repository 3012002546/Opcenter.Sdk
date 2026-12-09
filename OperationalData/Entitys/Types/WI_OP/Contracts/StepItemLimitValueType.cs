namespace Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

/// <summary>
/// Represents the StepItemLimitValueType value used by Opcenter.
/// </summary>
public class StepItemLimitValueType
{
    /// <summary>
    /// The Opcenter LowLimit input field. Maximum length: 255.
    /// </summary>
    public string? LowLimit { get; set; }

    /// <summary>
    /// The Opcenter HighLimit input field. Maximum length: 255.
    /// </summary>
    public string? HighLimit { get; set; }

    /// <summary>
    /// The Opcenter Target input field. Maximum length: 255.
    /// </summary>
    public string? Target { get; set; }

    /// <summary>
    /// The Opcenter AlertMin input field. Maximum length: 255.
    /// </summary>
    public string? AlertMin { get; set; }

    /// <summary>
    /// The Opcenter AlertMax input field. Maximum length: 255.
    /// </summary>
    public string? AlertMax { get; set; }

    /// <summary>
    /// The Opcenter CautionMin input field. Maximum length: 255.
    /// </summary>
    public string? CautionMin { get; set; }

    /// <summary>
    /// The Opcenter CautionMax input field. Maximum length: 255.
    /// </summary>
    public string? CautionMax { get; set; }

    /// <summary>
    /// The Opcenter OutOfLimitBhv input field. Maximum length: 255.
    /// </summary>
    public string? OutOfLimitBhv { get; set; }
}
