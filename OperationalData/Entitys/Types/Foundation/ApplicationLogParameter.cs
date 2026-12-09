namespace Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;

/// <summary>
/// An application log message parameter.
/// </summary>
public class ApplicationLogParameter
{
    /// <summary>
    /// The name of parameter in the application log message. Maximum length: 100
    /// </summary>
    public string? KeyName { get; set; }

    /// <summary>
    /// The value of parameter in the application log message. Maximum length: 512
    /// </summary>
    public string? ParamValue { get; set; }

    /// <summary>
    /// The primitive type of parameter in the application log message.
    /// </summary>
    public PrimitiveTypes ParamType { get; set; }
}
