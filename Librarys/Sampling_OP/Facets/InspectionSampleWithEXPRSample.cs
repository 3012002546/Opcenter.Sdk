using Opcenter.Sdk.Librarys.CHR_OP.Entities;

namespace Opcenter.Sdk.Librarys.Sampling_OP.Facets;

/// <summary>
/// The InspectionSampleWithEXPRSample facet published by Sampling_OP for InspectionSample.
/// </summary>
public interface IInspectionSampleWithEXPRSample : IInspectionSampleFacet
{
    /// <summary>
    /// The natural identifier of Sample Maximum length: 255
    /// </summary>
    string? SampleId { get; }
}

/// <summary>
/// The Sampling_OP extension of InspectionSample.
/// </summary>
public sealed class InspectionSampleWithEXPRSample : InspectionSampleFacet, IInspectionSampleWithEXPRSample
{
    /// <inheritdoc />
    public string? SampleId { get; set; }
}
