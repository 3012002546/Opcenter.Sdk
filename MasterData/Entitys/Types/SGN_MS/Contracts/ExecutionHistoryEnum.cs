namespace Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Contracts;

/// <summary>
/// Defines if the execution history management is enabled.
/// </summary>
public enum ExecutionHistoryEnum
{
    /// <summary>
    /// The Execution History information is never stored.
    /// </summary>
    Never = 1,

    /// <summary>
    /// The Execution History information is always stored.
    /// </summary>
    Always,

    /// <summary>
    /// The Execution History information is stored only if the Signal Rule execution fails.
    /// </summary>
    OnlyError
}
