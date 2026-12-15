using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// The common relationship between a InspectionOrderOperation and its extensions.
/// </summary>
public interface IInspectionOrderOperationFacet : IFacet
{
    /// <summary>
    /// The InspectionOrderOperation owning the facet.
    /// </summary>
    InspectionOrderOperation? InspectionOrderOperation { get; }

    /// <summary>
    /// The identifier of the owning InspectionOrderOperation.
    /// </summary>
    Guid? InspectionOrderOperation_Id { get; }
}

/// <summary>
/// Base type for facets attached to a InspectionOrderOperation.
/// </summary>
public class InspectionOrderOperationFacet : Facet<InspectionOrderOperation>, IInspectionOrderOperationFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public InspectionOrderOperation? InspectionOrderOperation => Parent;

    /// <inheritdoc />
    public Guid? InspectionOrderOperation_Id => ParentId;
}
