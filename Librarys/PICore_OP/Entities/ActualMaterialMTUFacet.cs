using System.Text.Json.Serialization;

namespace Opcenter.Sdk.Librarys.PICore_OP.Entities;

/// <summary>
/// The common relationship between a ActualMaterialMTU and its extensions.
/// </summary>
public interface IActualMaterialMTUFacet : IFacet
{
    /// <summary>
    /// The ActualMaterialMTU owning the facet.
    /// </summary>
    ActualMaterialMTU? ActualMaterialMTU { get; }

    /// <summary>
    /// The identifier of the owning ActualMaterialMTU.
    /// </summary>
    Guid? ActualMaterialMTU_Id { get; }
}

/// <summary>
/// Base type for facets attached to a ActualMaterialMTU.
/// </summary>
public class ActualMaterialMTUFacet : Facet<ActualMaterialMTU>, IActualMaterialMTUFacet
{
    /// <inheritdoc />
    [JsonIgnore]
    public ActualMaterialMTU? ActualMaterialMTU => Parent;

    /// <inheritdoc />
    public Guid? ActualMaterialMTU_Id => ParentId;
}
