using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// The common relationship between a OperationParameterSpecification and its extensions.
/// </summary>
public interface IOperationParameterSpecificationFacet : IFacet
{
    /// <summary>
    /// The OperationParameterSpecification owning the facet.
    /// </summary>
    OperationParameterSpecification? OperationParameterSpecification { get; }

    /// <summary>
    /// The identifier of the owning OperationParameterSpecification.
    /// </summary>
    Guid? OperationParameterSpecification_Id { get; }
}

/// <summary>
/// Base type for facets attached to a OperationParameterSpecification.
/// </summary>
public class OperationParameterSpecificationFacet : Facet<OperationParameterSpecification>, IOperationParameterSpecificationFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public OperationParameterSpecification? OperationParameterSpecification => Parent;

    /// <inheritdoc />
    public Guid? OperationParameterSpecification_Id => ParentId;
}
