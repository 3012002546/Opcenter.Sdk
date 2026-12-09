using System.Text.Json;

namespace Opcenter.Sdk.ReferenceData.ReadingFunctions.Reference;

/// <summary>
/// Retrieves units of measure with their related dimensions.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public sealed class GetUoMsWithDimension
    : ReadingFunctionBase<GetUoMsWithDimension, GetUoMsWithDimension.Request, GetUoMsWithDimension.Response>
{
    private GetUoMsWithDimension()
    {
    }

    /// <summary>
    /// Input parameters for the unit-of-measure lookup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates a request with an optional unit-of-measure identifier.
        /// </summary>
        /// <param name="uoMId">
        /// The optional identifier of the unit of measure.
        /// </param>
        public Request(Guid? uoMId = null)
        {
            UoMId = uoMId;
        }

        /// <summary>
        /// The identifier of the requested unit of measure, if specified.
        /// </summary>
        public Guid? UoMId { get; }
    }

    /// <summary>
    /// One unit of measure returned by the Reading Function.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural identifier of the unit of measure.
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the unit of measure.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The dimension associated with the unit of measure.
        /// </summary>
        public NamedReference? UoMDimension { get; init; }

        /// <summary>
        /// The identifier of the unit of measure.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// Additional information about the unit of measure.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Indicates whether the unit of measure is hidden.
        /// </summary>
        public bool? IsHidden { get; init; }

        /// <summary>
        /// Indicates whether the unit of measure is system defined.
        /// </summary>
        public bool? IsSystemDefined { get; init; }

        /// <summary>
        /// The time when the unit of measure was created.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The time when the unit of measure was last updated.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// Indicates whether the unit of measure is frozen.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The base unit of measure.
        /// </summary>
        public NamedReference? UoMBase { get; init; }

        /// <summary>
        /// The segregation tags associated with the unit of measure.
        /// </summary>
        public List<SegregationTag>? SegregationTags { get; init; }

        /// <summary>
        /// The identifier of the related dimension.
        /// </summary>
        public Guid? UoMDimension_Id { get; init; }

        /// <summary>
        /// The identifier of the base unit of measure.
        /// </summary>
        public Guid? UoMBase_Id { get; init; }
    }

    /// <summary>
    /// The names returned for a related dimension or base unit of measure.
    /// </summary>
    public sealed class NamedReference
    {
        /// <summary>
        /// The natural identifier of the related record.
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the related record.
        /// </summary>
        public string? Name { get; init; }
    }

    /// <summary>
    /// The data segregation tag returned with a unit of measure.
    /// </summary>
    public sealed class SegregationTag
    {
        /// <summary>
        /// The name of the tag.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information about the tag.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The color assigned to the tag.
        /// </summary>
        public string? Color { get; init; }

        /// <summary>
        /// Indicates whether the tag is relevant to logging.
        /// </summary>
        public bool? IsLogRelevant { get; init; }

        /// <summary>
        /// The raw OData value of the tag status returned by Opcenter.
        /// </summary>
        public JsonElement? TagStatus { get; init; }
    }
}
