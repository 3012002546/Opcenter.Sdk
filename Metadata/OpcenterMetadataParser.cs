using System.Xml;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Csdl;

namespace Opcenter.Sdk;

/// <summary>
/// Reads OData V4 EDMX without fetching external documents or resolving external entities.
/// </summary>
public static class OpcenterMetadataParser
{
    /// <summary>
    /// Parses a local or HTTP response stream. The caller retains ownership of the stream.
    /// </summary>
    public static OpcenterMetadata Parse(string app, Stream content)
    {
        ODataRoute.ValidateSegment(app, nameof(app));
        using var reader = XmlReader.Create(content, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = 16 * 1024 * 1024
        });
        try
        {
            if (reader.MoveToContent() != XmlNodeType.Element || reader.LocalName != "Edmx" ||
                reader.NamespaceURI != "http://docs.oasis-open.org/odata/ns/edmx" ||
                !CsdlReader.TryParse(reader, out var model, out _) || model.EntityContainer == null)
                throw InvalidMetadata();

            var elements = model.SchemaElements.ToArray();
            var entities = elements.OfType<IEdmEntityType>().Select(Describe)
                .ToDictionary(entity => entity.Name, StringComparer.Ordinal);
            var sets = model.EntityContainer.Elements.OfType<IEdmEntitySet>().Select(set =>
            {
                if (!entities.TryGetValue(set.EntityType().FullName(), out var type)) throw InvalidMetadata();
                return new EntitySetMetadata(set.Name, type);
            }).ToArray();
            var imports = model.EntityContainer.Elements.OfType<IEdmOperationImport>()
                .ToLookup(i => i.Operation, i => i.Name);
            OperationMetadata Published(IEdmOperation op) =>
                Operation(op) with { Imports = imports[op].ToArray() };
            return new OpcenterMetadata(app, sets, entities.Values.ToArray(),
                elements.OfType<IEdmComplexType>().Select(Describe).ToArray(),
                elements.OfType<IEdmEnumType>().Select(e => new EnumMetadata(e.FullName(),
                    e.Members.ToDictionary(m => m.Name, m => m.Value.Value))).ToArray(),
                elements.OfType<IEdmFunction>().Select(Published).ToArray(),
                elements.OfType<IEdmAction>().Select(Published).ToArray());
        }
        catch (Exception ex) when (ex is XmlException or ArgumentException or InvalidOperationException or FormatException)
        {
            throw InvalidMetadata();
        }
    }

    private static InvalidDataException InvalidMetadata() =>
        new("Expected an OData V4 EDMX document with a valid entity container.");

    private static EntityMetadata Describe(IEdmStructuredType type)
    {
        var properties = type.Properties().ToArray();
        var keys = type is IEdmEntityType entity
            ? entity.Key()?.Select(p => p.Name).ToArray() : null;
        return new EntityMetadata(type.FullTypeName(), type.BaseType?.FullTypeName(), keys ?? Array.Empty<string>(),
            properties.OfType<IEdmStructuralProperty>().Select(p => Field(p.Name, p.Type)).ToArray(),
            properties.OfType<IEdmNavigationProperty>().Select(p => Field(p.Name, p.Type)).ToArray());
    }

    private static OperationMetadata Operation(IEdmOperation op) =>
        new(op.FullName(), op.IsBound, op.Parameters.Select(p => Field(p.Name, p.Type)).ToArray(),
            op.ReturnType?.FullName());

    private static PropertyMetadata Field(string name, IEdmTypeReference type) =>
        new(name, type.FullName(), type.IsNullable,
            (type as IEdmStringTypeReference)?.MaxLength ?? (type as IEdmBinaryTypeReference)?.MaxLength,
            (type as IEdmDecimalTypeReference)?.Precision ?? (type as IEdmTemporalTypeReference)?.Precision,
            (type as IEdmDecimalTypeReference)?.Scale);
}
