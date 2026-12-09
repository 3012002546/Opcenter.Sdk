namespace Opcenter.Sdk.Apps.Search.Commands.Parameters;

/// <summary>
/// Use this parameter type to add information to a search request. You can configure the system in
/// order to execute the business logic associated with the specified event handler only if certain
/// conditions on the Envelope are satisfied.
/// </summary>
public sealed class Envelope
{
    /// <summary>
    /// The logical category related to events of the same type. Maximum length is 255.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// The user-defined value for the logical module that fired the event. Maximum length is 255.
    /// </summary>
    public string? Module { get; init; }

    /// <summary>
    /// The logical tag to mark the event. Maximum length is 255.
    /// </summary>
    public string? Tag { get; init; }

    /// <summary>
    /// The logical topic for this event in a specific category. Maximum length is 255.
    /// </summary>
    public string? Topic { get; init; }

    /// <summary>
    /// The user-defined classification field (1 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField1 { get; init; }

    /// <summary>
    /// The user-defined classification field (2 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField2 { get; init; }

    /// <summary>
    /// The user-defined classification field (3 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField3 { get; init; }

    /// <summary>
    /// The user-defined classification field (4 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField4 { get; init; }

    /// <summary>
    /// The user-defined classification field (5 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField5 { get; init; }

    /// <summary>
    /// The user-defined classification field (6 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField6 { get; init; }

    /// <summary>
    /// The user-defined classification field (7 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField7 { get; init; }

    /// <summary>
    /// The user-defined classification field (8 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField8 { get; init; }

    /// <summary>
    /// The user-defined classification field (9 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField9 { get; init; }

    /// <summary>
    /// The user-defined classification field (10 out of 10 available). Maximum length is 255.
    /// </summary>
    public string? UserField10 { get; init; }
}
