using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// The common relationship between a InspectionSample and its extensions.
/// </summary>
public interface IInspectionSampleFacet : IFacet
{
    /// <summary>
    /// The InspectionSample owning the facet.
    /// </summary>
    InspectionSample? InspectionSample { get; }

    /// <summary>
    /// The identifier of the owning InspectionSample.
    /// </summary>
    Guid? InspectionSample_Id { get; }
}

/// <summary>
/// Base type for facets attached to a InspectionSample.
/// </summary>
public class InspectionSampleFacet : Facet<InspectionSample>, IInspectionSampleFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public InspectionSample? InspectionSample => Parent;

    /// <inheritdoc />
    public Guid? InspectionSample_Id => ParentId;
}
