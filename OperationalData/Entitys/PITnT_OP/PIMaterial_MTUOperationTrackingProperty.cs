using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.PITnT_OP;

/// <summary>
/// Represents a custom property of the MTUOperationTracking entity. This property allows to enrich the
/// information that are going to be traced when an operation is executed.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public class PIMaterial_MTUOperationTrackingProperty : Entity<PIMaterial_MTUOperationTrackingProperty>
{
    /// <summary>
    /// The MTUOperationTracking Entity the property is assigned to.
    /// </summary>
    public PIMaterial_MTUOperationTracking? MTUOperationTracking { get; set; }

    /// <summary>
    /// The natural identifier of the Property. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string PropertyNId { get; set; } = string.Empty;

    /// <summary>
    /// The natural key identifier of the Unit of Measure used to express the PropertyValue. Maximum length:
    /// 255
    /// </summary>
    public string? PropertyUoMNId { get; set; }

    /// <summary>
    /// The value of the Property. Maximum length: 512
    /// </summary>
    public string? PropertyValue { get; set; }

    /// <summary>
    /// The type of the PropertyValue. Default: String
    /// </summary>
    public SupportedTypes PropertyType { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MTUOperationTracking.
    /// </summary>
    public Guid? MTUOperationTracking_Id { get; set; }
}
