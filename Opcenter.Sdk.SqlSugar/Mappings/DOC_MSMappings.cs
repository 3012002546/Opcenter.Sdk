using Opcenter.Sdk.Librarys.DOC_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class DOC_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Category)] = "dbo.Category_Siemens_Op_278606897",
        [typeof(Document)] = "dbo.Document_Siemens_O_1694986282",
        [typeof(DocumentCategory)] = "dbo.DocumentCategory_Sie_90900765",
        [typeof(DocumentEntityLink)] = "dbo.DocumentEntityLink_1775644455"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Category), nameof(Category.NId))] = true,
            [(typeof(Document), nameof(Document.IsCurrent))] = true,
            [(typeof(Document), nameof(Document.NId))] = true,
            [(typeof(Document), nameof(Document.RepositoryType))] = true,
            [(typeof(DocumentCategory), nameof(DocumentCategory.NId))] = true,
            [(typeof(DocumentEntityLink), nameof(DocumentEntityLink.DocumentNId))] = true,
            [(typeof(DocumentEntityLink), nameof(DocumentEntityLink.LinkedEntityId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Category), nameof(Category.Document))] = ToParent(
                nameof(Category.Document_Id), nameof(Category.Document_IsDeleted)),
            [(typeof(Document), nameof(Document.Category))] = ToChildren(
                nameof(Category.Document_Id), nameof(Category.Document_IsDeleted))
        };
}
