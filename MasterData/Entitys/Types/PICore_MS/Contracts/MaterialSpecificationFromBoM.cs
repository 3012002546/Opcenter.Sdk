using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this parameter type to define an Material Specification, starting from a BoM that can be added to a
/// Work Master Operation.
/// </summary>
public class MaterialSpecificationFromBoM
{
    /// <summary>
    /// The natural identifier of the BoM. Maximum length: 255
    /// </summary>
    public string BoMNId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the BoM. If this field is empty, the current revision of the BoM is used. Maximum
    /// length: 128.
    /// </summary>
    public string? BoMRevision { get; set; }

    /// <summary>
    /// The natural identifier of the BoM Item. Maximum length: 255
    /// </summary>
    public string BoMItemNId { get; set; } = string.Empty;

    /// <summary>
    /// Specifies in what order the Material will be used.
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// The quantity of Material.
    /// </summary>
    public QuantityParameterType? Quantity { get; set; }

    /// <summary>
    /// Classifies the Material depending on how it is used during the execution of a Work Order Operation,
    /// for example as consumed or produced. No predefined values are provided. Maximum length: 255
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
