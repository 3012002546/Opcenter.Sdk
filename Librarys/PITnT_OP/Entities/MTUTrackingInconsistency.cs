using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PITnT_OP.Entities;

/// <summary>
/// Represents a possible issue that may occur during the execution of a manufacturing operation. It can be
/// due to an error or a bad system configuration.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public class MTUTrackingInconsistency : Entity<MTUTrackingInconsistency>
{
    /// <summary>
    /// The code identifying the type of inconsistency. An example of inconsistency code is "errorCode10908".
    /// Maximum length: 255
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// The description of the inconsistency. An example of description is "The UoM {0} is not compatible with
    /// the UoM ({1}), used to express the quantity of Material identified by NId {2} and Revision: {3}. "
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// The set of information on a Manufacturing Operation (that could be Move, Create Identity,
    /// RemoveIdentity, Create, Delete) that involves one or more Material Tracking Units.
    /// </summary>
    public MTUOperationTracking? MTUOperationTracking { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MTUOperationTracking.
    /// </summary>
    public Guid? MTUOperationTracking_Id { get; set; }

    /// <summary>
    /// The logical deletion value of the related MTUOperationTracking used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? MTUOperationTracking_IsDeleted { get; set; }
}
