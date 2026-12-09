namespace Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class LogParameterType
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string ParameterKey { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string ParameterType { get; set; } = string.Empty;
}
