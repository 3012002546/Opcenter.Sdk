namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// Represents the failover mode for a redundant server set.
/// </summary>
public enum ServerRedundancyFailoverMode
{
    /// <summary>
    /// No server redundancy failover mode is configured.
    /// </summary>
    None,

    /// <summary>
    /// Failover mode that allows the client to connect to two servers in a Redundant Server Set .
    /// </summary>
    HotA
}
