using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.UDM_RF.Entities;

/// <summary>
/// Defines the conversion factor between a source Unit of Measure and a target Unit of Measure.
/// The conversion formula used is: TargetUoM = K0Multiplier * (K1Multiplier * SourceUoM)
/// exp(Exponent) + Addend
/// </summary>
[OpcenterApp(OpcenterApps.Reference)]
public class UoMFactor : Entity<UoMFactor>
{
    /// <summary>
    /// Multiplication factor used in the conversion formula.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is 1.
    /// </remarks>
    public decimal? K0Multiplier { get; set; }

    /// <summary>
    /// Addend parameter used in the conversion formula.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is 0.
    /// </remarks>
    public decimal? Addend { get; set; }

    /// <summary>
    /// Multiplication factor used in the conversion formula.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is 1.
    /// </remarks>
    public decimal? K1Multiplier { get; set; }

    /// <summary>
    /// Exponent parameter used in the conversion formula.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is 1.
    /// </remarks>
    public short? Exponent { get; set; }

    /// <summary>
    /// Flag that defines the visibility of the entity. If set to true, the entity is not
    /// displayed within the configuration environment.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsHidden { get; set; }

    /// <summary>
    /// Flag indicating if the UoM Factor has been created by the system. If set to true, the
    /// UoM Factor cannot be deleted.
    /// </summary>
    /// <remarks>
    /// The Opcenter default is false.
    /// </remarks>
    public bool? IsSystemDefined { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TargetUoM.
    /// </summary>
    public Guid? TargetUoM_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by SourceUoM.
    /// </summary>
    public Guid? SourceUoM_Id { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    /// <remarks>
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public UoM? TargetUoM { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    /// <remarks>
    /// Part of the logical key in the Opcenter model.
    /// </remarks>
    public UoM? SourceUoM { get; set; }

    /// <summary>
    /// The logical deletion value of the related UoM used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? TargetUoM_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related UoM used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? SourceUoM_IsDeleted { get; set; }
}
