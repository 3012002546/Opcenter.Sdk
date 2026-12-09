using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this parameter type when you define a Material Specification of a Operation
/// </summary>
public class MaterialSpecificationFromMaterial
{
    /// <summary>
    /// The natural identifier of the Material. Maximum length: 255
    /// </summary>
    public string MaterialNId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the Material. If this field is empty, the current revision of the Material is used.
    /// Maximum length: 128.
    /// </summary>
    public string? MaterialRevision { get; set; }

    /// <summary>
    /// Specifies the priority of the Material used when assigning it.
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// The quantity of Material.
    /// </summary>
    public QuantityParameterType? Quantity { get; set; }

    /// <summary>
    /// You can use this property to classify Material depending on how it is used during the execution of a
    /// Work Order Operation, for example as consumed or produced. No predefined values are provided. Maximum
    /// length: 255
    /// </summary>
    public string? Usage { get; set; }

    /// <summary>
    /// Specifies how the Material will be used during the execution of a Work Order Operation. For example,
    /// the Material could represent either the contribution or the result of the Work Order Operation. The
    /// pre-defined values that can be assigned to this property are: INPUT and OUTPUT. Maximum length: 255
    /// </summary>
    public string? Direction { get; set; }

    /// <summary>
    /// TRUE if the quantity assigned to the material specification can not be scaled. FALSE otherwise.
    /// </summary>
    public bool? FixedQuantity { get; set; }

    /// <summary>
    /// This field is used to indicate Materials related to each other. Maximum length: Max
    /// </summary>
    public string? SpecificationTag { get; set; }
}
