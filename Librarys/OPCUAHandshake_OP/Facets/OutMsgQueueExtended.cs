using Opcenter.Sdk.Librarys.IN_MSG_OP.Entities;

namespace Opcenter.Sdk.Librarys.OPCUAHandshake_OP.Facets;

/// <summary>
/// The OutMsgQueueExtended facet published by OPCUAHandshake_OP for OutMsgQueue.
/// </summary>
public interface IOutMsgQueueExtended : IOutMsgQueueFacet
{
    /// <summary>
    /// The Work Order natural key identifier. Maximum length: 255
    /// </summary>
    string? WorkOrderNId { get; }

    /// <summary>
    /// The Work Order Operation natural key identifier. Maximum length: 255
    /// </summary>
    string? WorkOrderOperationNId { get; }
}

/// <summary>
/// The OPCUAHandshake_OP extension of OutMsgQueue.
/// </summary>
public sealed class OutMsgQueueExtended : OutMsgQueueFacet, IOutMsgQueueExtended
{
    /// <inheritdoc />
    public string? WorkOrderNId { get; set; }

    /// <inheritdoc />
    public string? WorkOrderOperationNId { get; set; }
}
