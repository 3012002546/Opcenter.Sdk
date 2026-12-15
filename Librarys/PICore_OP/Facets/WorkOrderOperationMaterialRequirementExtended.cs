using Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.Librarys.PICore_OP.Facets;

/// <summary>
/// The WorkOrderOperationMaterialRequirementExtended facet published by PICore_OP for
/// WorkOrderOperationMaterialRequirement.
/// </summary>
public interface IWorkOrderOperationMaterialRequirementExtended : IWorkOrderOperationMaterialRequirementFacet
{
    /// <summary>
    /// The natural identifier of the BoM. This field is empty if the Material has not been chosen from a
    /// BoM. Maximum length: 255
    /// </summary>
    string? BoMNId { get; }

    /// <summary>
    /// The revision of the BoM. This field is empty if BoMNId field is empty. If the BoMNID field is not
    /// empty and this field is empty, the current revision of the BoM is used.
    /// </summary>
    string? BoMRevision { get; }

    /// <summary>
    /// The natural identifier of the BoM Item. Maximum length: 255
    /// </summary>
    string? BoMItemNId { get; }

    /// <summary>
    /// Specifies how the Material will be used during the execution of a Work Order Operation. For example,
    /// the material could represent either the contribution or the result of the Work Order Operation. The
    /// pre-defined values that can be assigned to this property are: INPUT and OUTPUT. Maximum length: 255
    /// </summary>
    string? Direction { get; }

    /// <summary>
    /// Classifies the Material depending on how it is used during the execution of a Work Order Operation,
    /// for example as consumed or produced. No predefined values are provided. Maximum length: 255
    /// </summary>
    string? Usage { get; }

    /// <summary>
    /// The natural identifier of the Equipment. Maximum length: 255
    /// </summary>
    string? EquipmentNId { get; }

    /// <summary>
    /// The natural identifier of the Equipment Graph. Maximum length: 255
    /// </summary>
    string? EquipmentGraphNId { get; }

    /// <summary>
    /// This field is used to indicate Materials related to each other. Maximum length: Max
    /// </summary>
    string? RequirementTag { get; }

    /// <summary>
    /// The Tolerance percentage that can be applied on the Material.
    /// </summary>
    decimal? Tolerance { get; }
}

/// <summary>
/// The PICore_OP extension of WorkOrderOperationMaterialRequirement.
/// </summary>
public sealed class WorkOrderOperationMaterialRequirementExtended : WorkOrderOperationMaterialRequirementFacet, IWorkOrderOperationMaterialRequirementExtended
{
    /// <inheritdoc />
    public string? BoMNId { get; set; }

    /// <inheritdoc />
    public string? BoMRevision { get; set; }

    /// <inheritdoc />
    public string? BoMItemNId { get; set; }

    /// <inheritdoc />
    public string? Direction { get; set; }

    /// <inheritdoc />
    public string? Usage { get; set; }

    /// <inheritdoc />
    public string? EquipmentNId { get; set; }

    /// <inheritdoc />
    public string? EquipmentGraphNId { get; set; }

    /// <inheritdoc />
    public string? RequirementTag { get; set; }

    /// <inheritdoc />
    public decimal? Tolerance { get; set; }
}
