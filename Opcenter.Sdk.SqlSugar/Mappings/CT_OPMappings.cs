using Opcenter.Sdk.Librarys.CT_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class CT_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ControlTaskNotification)] = "dbo.ControlTaskNotifica_489218556"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ControlTaskNotification), nameof(ControlTaskNotification.Task))] = ToParent(
                nameof(ControlTaskNotification.Task_Id), nameof(ControlTaskNotification.Task_IsDeleted))
        };
}
