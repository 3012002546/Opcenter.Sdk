namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// The possible outcome of the statuses.
/// </summary>
public enum StatusesOutcome
{
    /// <summary>
    /// Indicates a status which is not final.
    /// </summary>
    NoOutcome = 0,

    /// <summary>
    /// Indicates a final status which has completed correctly.
    /// </summary>
    Success = 1,

    /// <summary>
    /// Indicates a final status which has not completed correctly.
    /// </summary>
    Failure = 2,

    /// <summary>
    /// Indicates a final status which is skipped.
    /// </summary>
    Skip = 3
}
