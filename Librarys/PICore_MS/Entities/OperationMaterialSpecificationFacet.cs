using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_MS.Entities;

/// <summary>
/// The common relationship between a OperationMaterialSpecification and its extensions.
/// </summary>
public interface IOperationMaterialSpecificationFacet : IFacet
{
    /// <summary>
    /// The OperationMaterialSpecification owning the facet.
    /// </summary>
    OperationMaterialSpecification? OperationMaterialSpecification { get; }

    /// <summary>
    /// The identifier of the owning OperationMaterialSpecification.
    /// </summary>
    Guid? OperationMaterialSpecification_Id { get; }
}

/// <summary>
/// Base type for facets attached to a OperationMaterialSpecification.
/// </summary>
public class OperationMaterialSpecificationFacet : Facet<OperationMaterialSpecification>, IOperationMaterialSpecificationFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public OperationMaterialSpecification? OperationMaterialSpecification => Parent;

    /// <inheritdoc />
    public Guid? OperationMaterialSpecification_Id => ParentId;
}
