namespace Opcenter.Sdk.MasterData.Entitys.Types.SGN_MS.Contracts;

/// <summary>
/// Defines how the current Signal Rule is processed.
/// </summary>
public enum ExecutionModeEnum
{
    /// <summary>
    /// Defines that two or more instances of the current Signal Rule are executed in parallel.
    /// </summary>
    Parallel = 1,

    /// <summary>
    /// Defines that each Signal Rule instance is executed one at a time, after the previous instance invoked
    /// the Action.
    /// </summary>
    Sequential
}
