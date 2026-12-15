using Opcenter.Sdk.Librarys.PICore_OP.Entities;

namespace Opcenter.Sdk.Librarys.PICore_OP.Facets;

/// <summary>
/// The WorkProcessParametersMapping facet published by PICore_OP for
/// WorkOrderOperationParameterSpecification.
/// </summary>
public interface IWorkProcessParametersMapping : IWorkOrderOperationParameterSpecificationFacet
{
    /// <summary>
    /// The natural identifier of the Process Definition. Maximum length: 255
    /// </summary>
    string? ProcessDefinitionNId { get; }

    /// <summary>
    /// The revision of the Process Definition. This field cannot be empty.
    /// </summary>
    string? ProcessDefinitionRevision { get; }
}

/// <summary>
/// The PICore_OP extension of WorkOrderOperationParameterSpecification.
/// </summary>
public sealed class WorkProcessParametersMapping : WorkOrderOperationParameterSpecificationFacet, IWorkProcessParametersMapping
{
    /// <inheritdoc />
    public string? ProcessDefinitionNId { get; set; }

    /// <inheritdoc />
    public string? ProcessDefinitionRevision { get; set; }
}
