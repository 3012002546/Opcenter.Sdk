namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// Defines the possible procedures to import a configuration
/// </summary>
public enum ImportMode
{
    /// <summary>
    /// If selected resets the current configuration of Automation before importing the new one.
    /// </summary>
    Reset = 1,

    /// <summary>
    /// If selected the current configuration of Automation is merged with the new one.
    /// </summary>
    Replace,

    /// <summary>
    /// -
    /// </summary>
    Preserve
}
