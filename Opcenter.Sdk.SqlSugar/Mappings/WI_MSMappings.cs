using Opcenter.Sdk.Librarys.WI_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class WI_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(WI_ESScenario)] = "dbo.WI_ESScenario_Siem_1000630785",
        [typeof(WorkInstructionDefinition)] = "dbo.WorkInstructionDefi_275522137",
        [typeof(WorkInstructionDefinitionParameter)] = "dbo.WorkInstructionDef_1524179104",
        [typeof(WorkInstructionTemplate)] = "dbo.WorkInstructionTemp_226587936",
        [typeof(WorkInstructionTemplateParameter)] = "dbo.WorkInstructionTemp_728948989"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(WI_ESScenario), nameof(WI_ESScenario.WorkInstructionDefinitionId))] = true,
            [(typeof(WorkInstructionDefinition), nameof(WorkInstructionDefinition.IsCurrent))] = true,
            [(typeof(WorkInstructionDefinition), nameof(WorkInstructionDefinition.NId))] = true,
            [(typeof(WorkInstructionDefinitionParameter), nameof(WorkInstructionDefinitionParameter.Direction))] = true,
            [(typeof(WorkInstructionDefinitionParameter), nameof(WorkInstructionDefinitionParameter.IsReadOnly))] = true,
            [(typeof(WorkInstructionDefinitionParameter), nameof(WorkInstructionDefinitionParameter.NId))] = true,
            [(typeof(WorkInstructionDefinitionParameter), nameof(WorkInstructionDefinitionParameter.ParameterType))] = true,
            [(typeof(WorkInstructionTemplate), nameof(WorkInstructionTemplate.IsDefault))] = true,
            [(typeof(WorkInstructionTemplate), nameof(WorkInstructionTemplate.NId))] = true,
            [(typeof(WorkInstructionTemplateParameter), nameof(WorkInstructionTemplateParameter.Direction))] = true,
            [(typeof(WorkInstructionTemplateParameter), nameof(WorkInstructionTemplateParameter.IsReadOnly))] = true,
            [(typeof(WorkInstructionTemplateParameter), nameof(WorkInstructionTemplateParameter.NId))] = true,
            [(typeof(WorkInstructionTemplateParameter), nameof(WorkInstructionTemplateParameter.ParameterType))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(WorkInstructionDefinition), nameof(WorkInstructionDefinition.Design))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(WorkInstructionDefinition), nameof(WorkInstructionDefinition.Parameters))] = ToChildren(
                nameof(WorkInstructionDefinitionParameter.WorkInstructionDefinition_Id),
                nameof(WorkInstructionDefinitionParameter.WorkInstructionDefinition_IsDeleted)),
            [(typeof(WorkInstructionDefinitionParameter), nameof(WorkInstructionDefinitionParameter.WorkInstructionDefinition))] = ToParent(
                nameof(WorkInstructionDefinitionParameter.WorkInstructionDefinition_Id), nameof(WorkInstructionDefinitionParameter.WorkInstructionDefinition_IsDeleted)),
            [(typeof(WorkInstructionTemplate), nameof(WorkInstructionTemplate.WorkInstructionTemplateParameters))] = ToChildren(
                nameof(WorkInstructionTemplateParameter.WorkInstructionTemplate_Id), nameof(WorkInstructionTemplateParameter.WorkInstructionTemplate_IsDeleted)),
            [(typeof(WorkInstructionTemplateParameter), nameof(WorkInstructionTemplateParameter.WorkInstructionTemplate))] = ToParent(
                nameof(WorkInstructionTemplateParameter.WorkInstructionTemplate_Id), nameof(WorkInstructionTemplateParameter.WorkInstructionTemplate_IsDeleted))
        };
}
