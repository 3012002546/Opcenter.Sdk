using Opcenter.Sdk.Librarys.Read_Chn.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class Read_ChnMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(FormulaCategoryInfo)] = "dbo.FormulaCategoryInfo_231784524",
        [typeof(FormulaInfo)] = "dbo.FormulaInfo_Siemens_155547875",
        [typeof(MasterRecipeInfo)] = "dbo.MasterRecipeInfo_Si_974395258"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(FormulaCategoryInfo), nameof(FormulaCategoryInfo.PCellName))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(FormulaInfo), nameof(FormulaInfo.Header)),
            (typeof(MasterRecipeInfo), nameof(MasterRecipeInfo.Header))
        };
}
