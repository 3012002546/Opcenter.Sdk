using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.IN_MSG_OP.Entities;

/// <summary>
/// The common relationship between a OutMsgQueue and its extensions.
/// </summary>
public interface IOutMsgQueueFacet : IFacet
{
    /// <summary>
    /// The OutMsgQueue owning the facet.
    /// </summary>
    OutMsgQueue? OutMsgQueue { get; }

    /// <summary>
    /// The identifier of the owning OutMsgQueue.
    /// </summary>
    Guid? OutMsgQueue_Id { get; }
}

/// <summary>
/// Base type for facets attached to a OutMsgQueue.
/// </summary>
public class OutMsgQueueFacet : Facet<OutMsgQueue>, IOutMsgQueueFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public OutMsgQueue? OutMsgQueue => Parent;

    /// <inheritdoc />
    public Guid? OutMsgQueue_Id => ParentId;
}
