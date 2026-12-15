using Opcenter.Sdk.Librarys.PICore_MS.Entities;

namespace Opcenter.Sdk.Librarys.PICore_MS.Facets;

/// <summary>
/// The ProcessDefinitionParametersMapping facet published by PICore_MS for
/// OperationParameterSpecification.
/// </summary>
public interface IProcessDefinitionParametersMapping : IOperationParameterSpecificationFacet
{
    /// <summary>
    /// The natural identifier of the Process Definition. Maximum length: 255
    /// </summary>
    string? ProcessDefinitionNId { get; }

    /// <summary>
    /// The revision of the Process Definition. If this field is empty, the current revision of the Process
    /// Definition is used.
    /// </summary>
    string? ProcessDefinitionRevision { get; }

    /// <summary>
    /// The natural key identifier of the Process Definition Parameter. Maximum length: 255
    /// </summary>
    string? ProcessDefinitionParameterNId { get; }
}

/// <summary>
/// The PICore_MS extension of OperationParameterSpecification.
/// </summary>
public sealed class ProcessDefinitionParametersMapping : OperationParameterSpecificationFacet, IProcessDefinitionParametersMapping
{
    /// <inheritdoc />
    public string? ProcessDefinitionNId { get; set; }

    /// <inheritdoc />
    public string? ProcessDefinitionRevision { get; set; }

    /// <inheritdoc />
    public string? ProcessDefinitionParameterNId { get; set; }
}
