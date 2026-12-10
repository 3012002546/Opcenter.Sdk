using Opcenter.Sdk.Librarys.BPF_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class BPF_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ProcessContextDefinition)] = "dbo.ProcessContextDefin_744805288",
        [typeof(ProcessContextDefinitionUserField)] = "dbo.ProcessContextDefini_97885851",
        [typeof(ProcessDefinition)] = "dbo.ProcessDefinition__1680138349",
        [typeof(ProcessDefinitionParameter)] = "dbo.ProcessDefinitionP_2065629592",
        [typeof(ProcessTemplate)] = "dbo.ProcessTemplate_Sie_808422097",
        [typeof(ProcessTemplateParameter)] = "dbo.ProcessTemplatePar_1449413655"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ProcessContextDefinition), nameof(ProcessContextDefinition.NId))] = true,
            [(typeof(ProcessContextDefinitionUserField), nameof(ProcessContextDefinitionUserField.NId))] = true,
            [(typeof(ProcessContextDefinitionUserField), nameof(ProcessContextDefinitionUserField.UserFieldType))] = true,
            [(typeof(ProcessDefinition), nameof(ProcessDefinition.IsCurrent))] = true,
            [(typeof(ProcessDefinition), nameof(ProcessDefinition.IsExecutable))] = true,
            [(typeof(ProcessDefinition), nameof(ProcessDefinition.NId))] = true,
            [(typeof(ProcessDefinitionParameter), nameof(ProcessDefinitionParameter.Direction))] = true,
            [(typeof(ProcessDefinitionParameter), nameof(ProcessDefinitionParameter.IsReadOnly))] = true,
            [(typeof(ProcessDefinitionParameter), nameof(ProcessDefinitionParameter.NId))] = true,
            [(typeof(ProcessDefinitionParameter), nameof(ProcessDefinitionParameter.ParameterType))] = true,
            [(typeof(ProcessTemplate), nameof(ProcessTemplate.IsDefault))] = true,
            [(typeof(ProcessTemplate), nameof(ProcessTemplate.IsSystemDefined))] = true,
            [(typeof(ProcessTemplate), nameof(ProcessTemplate.NId))] = true,
            [(typeof(ProcessTemplateParameter), nameof(ProcessTemplateParameter.Direction))] = true,
            [(typeof(ProcessTemplateParameter), nameof(ProcessTemplateParameter.IsReadOnly))] = true,
            [(typeof(ProcessTemplateParameter), nameof(ProcessTemplateParameter.NId))] = true,
            [(typeof(ProcessTemplateParameter), nameof(ProcessTemplateParameter.ParameterType))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(ProcessDefinition), nameof(ProcessDefinition.Design))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ProcessContextDefinitionUserField), nameof(ProcessContextDefinitionUserField.ProcessContextDefinition))] = ToParent(
                nameof(ProcessContextDefinitionUserField.ProcessContextDefinition_Id), nameof(ProcessContextDefinitionUserField.ProcessContextDefinition_IsDeleted)),
            [(typeof(ProcessDefinitionParameter), nameof(ProcessDefinitionParameter.ProcessDefinition))] = ToParent(
                nameof(ProcessDefinitionParameter.ProcessDefinition_Id), nameof(ProcessDefinitionParameter.ProcessDefinition_IsDeleted)),
            [(typeof(ProcessTemplate), nameof(ProcessTemplate.ProcessTemplateParameters))] = ToChildren(
                nameof(ProcessTemplateParameter.ProcessTemplate_Id), nameof(ProcessTemplateParameter.ProcessTemplate_IsDeleted)),
            [(typeof(ProcessTemplateParameter), nameof(ProcessTemplateParameter.ProcessTemplate))] = ToParent(
                nameof(ProcessTemplateParameter.ProcessTemplate_Id), nameof(ProcessTemplateParameter.ProcessTemplate_IsDeleted))
        };
}
