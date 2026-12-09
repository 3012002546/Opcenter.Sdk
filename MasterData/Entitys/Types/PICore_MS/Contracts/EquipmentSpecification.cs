namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this parameter type to define an Equipment Specification that can be added to a Work Master Operation.
/// </summary>
public class EquipmentSpecification
{
    /// <summary>
    /// The natural identifier of the Equipment Group. Maximum length: 255
    /// </summary>
    public string? EquipmentGroupNId { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Specifies the priority of the Equipment/Equipment Group used when assigning it to the Work Master
    /// Operation.
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// This field is used to indicate Equipments related to each other. Maximum length: Max
    /// </summary>
    public string? SpecificationTag { get; set; }

    /// <summary>
    /// TRUE if the Equipment Specification is the most relevant in the list; FALSE otherwise. This property
    /// applies to Equipment Group only. Only one Equipment Specification can be set as Main.
    /// </summary>
    public bool? IsMain { get; set; }
}
