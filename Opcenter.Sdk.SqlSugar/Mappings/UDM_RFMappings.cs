using Opcenter.Sdk.Librarys.UDM_RF.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class UDM_RFMappings : StandardEntityMappings
{
    private const string StatusBehaviorDefinitionTable = "dbo.StatusBehaviorDefi_1505517750";
    private const string StatusTable = "dbo.Status_Siemens_Sim_2045546455";

    private static readonly AssociationTable BehaviorStatuses = new(
        typeof(StatusBehaviorStatusLink),
        "dbo.StatusBehaviorDefi_1235314484",
        new(StatusBehaviorDefinitionTable,
            nameof(StatusBehaviorStatusLink.StatusBehaviorDefinition_Id),
            nameof(StatusBehaviorStatusLink.StatusBehaviorDefinition_IsDeleted)),
        new(StatusTable,
            nameof(StatusBehaviorStatusLink.Status_Id),
            nameof(StatusBehaviorStatusLink.Status_IsDeleted)));

    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(StatusBehaviorStatusLink)] = BehaviorStatuses.Table,
        [typeof(Counter)] = "dbo.Counter_Siemens_Si_1221226412",
        [typeof(CustomPart)] = "dbo.CustomPart_Siemens__826787275",
        [typeof(NumberingPattern)] = "dbo.NumberingPattern_Si_787526314",
        [typeof(NumberingPatternEntity)] = "dbo.NumberingPatternEn_1068548328",
        [typeof(NumberingPatternEntityInfo)] = "dbo.NumberingPatternEn_1414843593",
        [typeof(NumberingPatternParameter)] = "dbo.NumberingPatternPa_1271659276",
        [typeof(NumberingPatternPart)] = "dbo.NumberingPatternPar_971705477",
        [typeof(PrefilledRegularExpression)] = "dbo.PrefilledRegularEx_2079796100",
        [typeof(StateMachine)] = "dbo.StateMachine_Sieme_1041717748",
        [typeof(Status)] = StatusTable,
        [typeof(StatusBehaviorDefinition)] = StatusBehaviorDefinitionTable,
        [typeof(StatusDefinition)] = "dbo.StatusDefinition_S_1570320917",
        [typeof(StatusTransition)] = "dbo.StatusTransition_S_1553768029",
        [typeof(StatusTransitionDefinition)] = "dbo.StatusTransitionDe_1804470625",
        [typeof(UoM)] = "dbo.UoM_Siemens_Simati_1027974907",
        [typeof(UoMDimension)] = "dbo.UoMDimension_Siemen_723335141",
        [typeof(UoMFactor)] = "dbo.UoMFactor_Siemens__1410949202"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Counter), nameof(Counter.IsHidden))] = true,
            [(typeof(Counter), nameof(Counter.NId))] = true,
            [(typeof(CustomPart), nameof(CustomPart.NId))] = true,
            [(typeof(CustomPart), nameof(CustomPart.Name))] = true,
            [(typeof(NumberingPattern), nameof(NumberingPattern.EntityTypeNId))] = true,
            [(typeof(NumberingPattern), nameof(NumberingPattern.NId))] = true,
            [(typeof(NumberingPatternEntity), nameof(NumberingPatternEntity.NId))] = true,
            [(typeof(NumberingPatternEntityInfo), nameof(NumberingPatternEntityInfo.AppName))] = true,
            [(typeof(NumberingPatternEntityInfo), nameof(NumberingPatternEntityInfo.EntityName))] = true,
            [(typeof(NumberingPatternEntityInfo), nameof(NumberingPatternEntityInfo.EntityProperty))] = true,
            [(typeof(NumberingPatternParameter), nameof(NumberingPatternParameter.NId))] = true,
            [(typeof(NumberingPatternPart), nameof(NumberingPatternPart.Sequence))] = true,
            [(typeof(StateMachine), nameof(StateMachine.IsHidden))] = true,
            [(typeof(StateMachine), nameof(StateMachine.IsSystemDefined))] = true,
            [(typeof(StateMachine), nameof(StateMachine.NId))] = true,
            [(typeof(Status), nameof(Status.IsHidden))] = true,
            [(typeof(Status), nameof(Status.IsInitial))] = true,
            [(typeof(Status), nameof(Status.IsSystemDefined))] = true,
            [(typeof(Status), nameof(Status.NId))] = true,
            [(typeof(Status), nameof(Status.Outcome))] = true,
            [(typeof(StatusBehaviorDefinition), nameof(StatusBehaviorDefinition.NId))] = true,
            [(typeof(StatusDefinition), nameof(StatusDefinition.IsHidden))] = true,
            [(typeof(StatusDefinition), nameof(StatusDefinition.IsSystemDefined))] = true,
            [(typeof(StatusDefinition), nameof(StatusDefinition.NId))] = true,
            [(typeof(StatusDefinition), nameof(StatusDefinition.Outcome))] = true,
            [(typeof(StatusTransition), nameof(StatusTransition.DoRaiseEvent))] = true,
            [(typeof(StatusTransition), nameof(StatusTransition.IsHidden))] = true,
            [(typeof(StatusTransition), nameof(StatusTransition.IsSystemDefined))] = true,
            [(typeof(StatusTransition), nameof(StatusTransition.Verb))] = true,
            [(typeof(StatusTransitionDefinition), nameof(StatusTransitionDefinition.IsHidden))] = true,
            [(typeof(StatusTransitionDefinition), nameof(StatusTransitionDefinition.IsSystemDefined))] = true,
            [(typeof(StatusTransitionDefinition), nameof(StatusTransitionDefinition.Verb))] = true,
            [(typeof(UoM), nameof(UoM.IsHidden))] = true,
            [(typeof(UoM), nameof(UoM.IsSystemDefined))] = true,
            [(typeof(UoM), nameof(UoM.NId))] = true,
            [(typeof(UoMDimension), nameof(UoMDimension.IsHidden))] = true,
            [(typeof(UoMDimension), nameof(UoMDimension.IsSystemDefined))] = true,
            [(typeof(UoMDimension), nameof(UoMDimension.NId))] = true,
            [(typeof(UoMFactor), nameof(UoMFactor.Addend))] = true,
            [(typeof(UoMFactor), nameof(UoMFactor.Exponent))] = true,
            [(typeof(UoMFactor), nameof(UoMFactor.IsHidden))] = true,
            [(typeof(UoMFactor), nameof(UoMFactor.IsSystemDefined))] = true,
            [(typeof(UoMFactor), nameof(UoMFactor.K0Multiplier))] = true,
            [(typeof(UoMFactor), nameof(UoMFactor.K1Multiplier))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(NumberingPatternEntityInfo), nameof(NumberingPatternEntityInfo.NumberingPatternEntityNId))] = ToParent(
                nameof(NumberingPatternEntityInfo.NumberingPatternEntityNId_Id), nameof(NumberingPatternEntityInfo.NumberingPatternEntityNId_IsDeleted)),
            [(typeof(NumberingPatternParameter), nameof(NumberingPatternParameter.NumberingPatternEntity))] = ToParent(
                nameof(NumberingPatternParameter.NumberingPatternEntity_Id), nameof(NumberingPatternParameter.NumberingPatternEntity_IsDeleted)),
            [(typeof(NumberingPatternPart), nameof(NumberingPatternPart.Counter))] = ToParent(
                nameof(NumberingPatternPart.Counter_Id), nameof(NumberingPatternPart.Counter_IsDeleted)),
            [(typeof(NumberingPatternPart), nameof(NumberingPatternPart.NumberingPattern))] = ToParent(
                nameof(NumberingPatternPart.NumberingPattern_Id), nameof(NumberingPatternPart.NumberingPattern_IsDeleted)),
            [(typeof(Status), nameof(Status.StateMachine))] = ToParent(
                nameof(Status.StateMachine_Id), nameof(Status.StateMachine_IsDeleted)),
            [(typeof(StatusTransition), nameof(StatusTransition.SourceStatus))] = ToParent(
                nameof(StatusTransition.SourceStatus_Id), nameof(StatusTransition.SourceStatus_IsDeleted)),
            [(typeof(StatusTransition), nameof(StatusTransition.TargetStatus))] = ToParent(
                nameof(StatusTransition.TargetStatus_Id), nameof(StatusTransition.TargetStatus_IsDeleted)),
            [(typeof(UoM), nameof(UoM.UoMBase))] = ToParent(
                nameof(UoM.UoMBase_Id), nameof(UoM.UoMBase_IsDeleted)),
            [(typeof(UoM), nameof(UoM.UoMDimension))] = ToParent(
                nameof(UoM.UoMDimension_Id), nameof(UoM.UoMDimension_IsDeleted)),
            [(typeof(UoMFactor), nameof(UoMFactor.SourceUoM))] = ToParent(
                nameof(UoMFactor.SourceUoM_Id), nameof(UoMFactor.SourceUoM_IsDeleted)),
            [(typeof(UoMFactor), nameof(UoMFactor.TargetUoM))] = ToParent(
                nameof(UoMFactor.TargetUoM_Id), nameof(UoMFactor.TargetUoM_IsDeleted))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>> AssociationNavigations { get; } =
        new Dictionary<(Type, string), Func<Navigate>>
        {
            [(typeof(StatusBehaviorDefinition), nameof(StatusBehaviorDefinition.Statuses))] = BehaviorStatuses.FromLeft
        };

    internal sealed class StatusBehaviorStatusLink
    {
        public Guid StatusBehaviorDefinition_Id { get; set; }

        public long? StatusBehaviorDefinition_IsDeleted { get; set; }

        public Guid Status_Id { get; set; }

        public long? Status_IsDeleted { get; set; }
    }
}
