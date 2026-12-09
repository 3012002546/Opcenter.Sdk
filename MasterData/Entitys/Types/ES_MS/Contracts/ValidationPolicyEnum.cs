namespace Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts;

/// <summary>
/// Defines if the signatures must be inserted according to a predefined order or not.
/// </summary>
public enum ValidationPolicyEnum
{
    /// <summary>
    /// If used, signatures can be provided in any order.
    /// </summary>
    Unordered,

    /// <summary>
    /// If used, signatures must be provided according to a predifined order.
    /// </summary>
    Sequential
}
