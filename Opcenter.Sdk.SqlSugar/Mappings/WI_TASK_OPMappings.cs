using Opcenter.Sdk.Librarys.WI_TASK_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class WI_TASK_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(WITask_WIReference)] = "dbo.WIReference_Siemen_1084886858"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(WITask_WIReference), nameof(WITask_WIReference.WorkInstructionId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(WITask_WIReference), nameof(WITask_WIReference.Task))] = ToParent(
                nameof(WITask_WIReference.Task_Id), nameof(WITask_WIReference.Task_IsDeleted))
        };
}
