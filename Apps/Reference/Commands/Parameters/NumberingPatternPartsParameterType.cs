namespace Opcenter.Sdk.Apps.Reference.Commands.Parameters;

/// <summary>
/// Represents all the possible parts of the Numbering Pattern.
/// </summary>
public sealed class NumberingPatternPartsParameterType
{
    /// <summary>
    /// The constant string value that is an optional part of the Numbering Pattern. Maximum length is /// 255.
    /// </summary>
    public string? Constant { get; init; }

    /// <summary>
    /// The primary key identifier of the Counter.
    /// </summary>
    public Guid? CounterId { get; init; }

    /// <summary>
    /// The natural identifier of the parameter defined as an optional part of the Numbering
    /// Pattern. Maximum length is 255.
    /// </summary>
    public string? ParameterNId { get; init; }

    /// <summary>
    /// The string representing the date format defined as an optional part of the Numbering
    /// Pattern. Maximum length is 255.
    /// </summary>
    public string? Timestamp { get; init; }

    /// <summary>
    /// -Maximum length: 255.
    /// </summary>
    public string? RegularExpression { get; init; }

    /// <summary>
    /// -Maximum length: 255.
    /// </summary>
    public string? CustomPart { get; init; }
}
