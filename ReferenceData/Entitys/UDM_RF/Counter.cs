namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF;

/// <summary>
/// Defines a progressive numeric value used within the Numbering Pattern.
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class Counter : Entity<Counter>
{
    /// <summary>
    /// The natural key identifier of the Counter.
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Counter.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Counter.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The lowest starting value of the Counter.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is 0.
    /// </remarks>
    public long? Seed { get; set; }

    /// <summary>
    /// The incremental value added to the previous value of the Counter. Only positive values
    /// are supported.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is 1.
    /// </remarks>
    public long? Increment { get; set; }

    /// <summary>
    /// The highest value to be reached before reset. If not specified, it is never reset and a
    /// possible overfloat error can be raised
    /// </summary>
    public long? MaxValue { get; set; }

    /// <summary>
    /// Enables zeros to be added before the first nonzero digit in a numeric string. The
    /// default value is False.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? LeadingZeros { get; set; }

    /// <summary>
    /// Defines when the reset takes place. Date format can be one of the following: "yyyy-ww",
    /// "yyyy", "yyyy-MM", "MM", "ww", "dd". The default value: an empty string
    /// </summary>
    /// <remarks>
    /// Maximum length is 255.
    /// </remarks>
    public string? TimeBasedReset { get; set; }

    /// <summary>
    /// Flag that defines the visibility of the entity. If set to true, the entity is not
    /// displayed within the configuration environment.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool IsHidden { get; set; }

    /// <summary>
    /// Enables a counter to be transactional when set as True. The default value is False.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsTransactional { get; set; }
}
