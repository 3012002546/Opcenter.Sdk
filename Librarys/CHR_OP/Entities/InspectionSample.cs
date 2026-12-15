using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.CHR_OP.Entities;

/// <summary>
/// Acquired Sample of a Runtime Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class InspectionSample : Entity<InspectionSample>
{
    private List<InspectionSampleFacet>? _facets;

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public InspectionAcquisitionContext? InspectionAcquisitionContext { get; set; }

    /// <summary>
    /// Indicates if the measures of the acquired sample have some violations.
    /// </summary>
    public bool? AnyViolation { get; set; }

    /// <summary>
    /// Timestamp of the latest measured value.
    /// </summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    /// The user who performed the last value update. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// The primary key identifier of Electronic Signature Scenario instance.
    /// </summary>
    public Guid? ScenarioInstanceId { get; set; }

    /// <summary>
    /// Flag indicating whether the completed Inspection Definition needs to be reviewed or not. Set it to
    /// true to review the Inspection Definition.
    /// </summary>
    public bool? IsSignaturePending { get; set; }

    /// <summary>
    /// The number of rows in which the sketch is divided for.
    /// </summary>
    public int? SketchRows { get; set; }

    /// <summary>
    /// The number of columns in which the sketch is divided for.
    /// </summary>
    public int? SketchColumns { get; set; }

    /// <summary>
    /// The sketch mime type. Maximum length: 255
    /// </summary>
    public string? SketchMimeType { get; set; }

    /// <summary>
    /// Flag indicating whether the retrieved Inspection sample value is confirmed and cannot be changed
    /// anymore. Default: false
    /// </summary>
    public bool? IsConfirmed { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Sketch.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.Foundation.File? Sketch_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Sketch_Id.
    /// </summary>
    public Guid? Sketch_Id_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MasterSketch.
    /// </summary>
    public global::Opcenter.Sdk.Librarys.Foundation.File? MasterSketch_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MasterSketch_Id.
    /// </summary>
    public Guid? MasterSketch_Id_Id { get; set; }

    /// <summary>
    /// The Opcenter VisualDetectedFailures field.
    /// </summary>
    public List<VisualDetectedFailure>? VisualDetectedFailures { get; set; }

    /// <summary>
    /// The Opcenter InspectionValues field.
    /// </summary>
    public List<InspectionValue>? InspectionValues { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by InspectionAcquisitionContext.
    /// </summary>
    public Guid? InspectionAcquisitionContext_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related InspectionAcquisitionContext used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? InspectionAcquisitionContext_IsDeleted { get; set; }

    /// <summary>
    /// The facets loaded for this InspectionSample. Use OfType to select a particular extension.
    /// </summary>
    [JsonIgnore]
    [PublishedIn(OpcenterApps.WorkInstruction)]
    public List<InspectionSampleFacet>? Facets
    {
        get => _facets;
        set => _facets = Facet<InspectionSample>.Attach(this, value);
    }
}
