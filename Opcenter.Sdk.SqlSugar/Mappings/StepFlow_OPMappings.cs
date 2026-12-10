using Opcenter.Sdk.Librarys.StepFlow_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class StepFlow_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Step)] = "dbo.Step_Siemens_Opcent_112561095",
        [typeof(StepFlow)] = "dbo.StepFlow_Siemens_Opc_86902744",
        [typeof(StepTransition)] = "dbo.StepTransition_Sie_1756881917"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Step), nameof(Step.StepFlow))] = ToParent(
                nameof(Step.StepFlow_Id), nameof(Step.StepFlow_IsDeleted)),
            [(typeof(Step), nameof(Step.StepTransitions))] = ToChildren(
                nameof(StepTransition.Step_Id), nameof(StepTransition.Step_IsDeleted)),
            [(typeof(StepFlow), nameof(StepFlow.Steps))] = ToChildren(
                nameof(Step.StepFlow_Id), nameof(Step.StepFlow_IsDeleted)),
            [(typeof(StepTransition), nameof(StepTransition.Step))] = ToParent(
                nameof(StepTransition.Step_Id), nameof(StepTransition.Step_IsDeleted))
        };
}
