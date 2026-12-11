using Opcenter.Sdk.Librarys.StepFlow_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class StepFlow_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(StepDefinition)] = "dbo.StepDefinition_Sie_1141358142",
        [typeof(StepDefinitionTransition)] = "dbo.StepDefinitionTran_1001639164",
        [typeof(StepFlowDefinition)] = "dbo.StepFlowDefinition_1453777630",
        [typeof(StepTemplate)] = "dbo.StepTemplate_Sieme_1526690080",
        [typeof(StepTemplateTransition)] = "dbo.StepTemplateTransi_1286672203"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(StepDefinition), nameof(StepDefinition.NId))] = true,
            [(typeof(StepDefinition), nameof(StepDefinition.StepFlowDefinitionNId))] = true,
            [(typeof(StepDefinitionTransition), nameof(StepDefinitionTransition.NId))] = true,
            [(typeof(StepDefinitionTransition), nameof(StepDefinitionTransition.StepDefinitionNId))] = true,
            [(typeof(StepDefinitionTransition), nameof(StepDefinitionTransition.StepFlowDefinitionNId))] = true,
            [(typeof(StepFlowDefinition), nameof(StepFlowDefinition.NId))] = true,
            [(typeof(StepTemplate), nameof(StepTemplate.NId))] = true,
            [(typeof(StepTemplateTransition), nameof(StepTemplateTransition.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(StepTemplate), nameof(StepTemplate.Transitions))] = ToChildren(
                nameof(StepTemplateTransition.ParentStep_Id),
                nameof(StepTemplateTransition.ParentStep_IsDeleted)),
            [(typeof(StepDefinition), nameof(StepDefinition.StepFlowDefinition))] = ToParent(
                nameof(StepDefinition.StepFlowDefinition_Id), nameof(StepDefinition.StepFlowDefinition_IsDeleted)),
            [(typeof(StepDefinition), nameof(StepDefinition.StepDefinitionTransitions))] = ToChildren(
                nameof(StepDefinitionTransition.StepDefinition_Id), nameof(StepDefinitionTransition.StepDefinition_IsDeleted)),
            [(typeof(StepDefinitionTransition), nameof(StepDefinitionTransition.StepDefinition))] = ToParent(
                nameof(StepDefinitionTransition.StepDefinition_Id), nameof(StepDefinitionTransition.StepDefinition_IsDeleted)),
            [(typeof(StepFlowDefinition), nameof(StepFlowDefinition.StepDefinitions))] = ToChildren(
                nameof(StepDefinition.StepFlowDefinition_Id), nameof(StepDefinition.StepFlowDefinition_IsDeleted)),
            [(typeof(StepTemplateTransition), nameof(StepTemplateTransition.ParentStep))] = ToParent(
                nameof(StepTemplateTransition.ParentStep_Id), nameof(StepTemplateTransition.ParentStep_IsDeleted))
        };
}
