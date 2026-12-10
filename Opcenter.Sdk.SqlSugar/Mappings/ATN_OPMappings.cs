using Opcenter.Sdk.Librarys.ATN_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class ATN_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(AutomationNode)] = "dbo.AutomationNode_Sieme_81423879"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(AutomationNode), nameof(AutomationNode.NId))] = true
        };
}
