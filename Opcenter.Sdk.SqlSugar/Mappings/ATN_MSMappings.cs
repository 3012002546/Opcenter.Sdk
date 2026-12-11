using Opcenter.Sdk.Librarys.ATN_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class ATN_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(AcquisitionCycle)] = "dbo.AcquisitionCycle_Si_510088176",
        [typeof(ActivationHistory)] = "dbo.ActivationHistory_Si_48913717",
        [typeof(AutomationChannel)] = "dbo.AutomationChannel__1245206354",
        [typeof(AutomationNodeInstance)] = "dbo.AutomationNodeInst_1936729108",
        [typeof(AutomationNodeInstanceParameter)] = "dbo.AutomationNodeInst_1467553229",
        [typeof(AutomationNodeType)] = "dbo.AutomationNodeType__836042976",
        [typeof(AutomationNodeTypeParameter)] = "dbo.AutomationNodeType_1499804581",
        [typeof(VersionHistory)] = "dbo.VersionHistory_Sie_1410394548"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(AcquisitionCycle), nameof(AcquisitionCycle.Interval))] = true,
            [(typeof(AcquisitionCycle), nameof(AcquisitionCycle.IsCurrent))] = true,
            [(typeof(AcquisitionCycle), nameof(AcquisitionCycle.NId))] = true,
            [(typeof(AcquisitionCycle), nameof(AcquisitionCycle.StartingTimeKind))] = true,
            [(typeof(ActivationHistory), nameof(ActivationHistory.Expiration))] = true,
            [(typeof(ActivationHistory), nameof(ActivationHistory.IsFullActivation))] = true,
            [(typeof(ActivationHistory), nameof(ActivationHistory.ItemsCount))] = true,
            [(typeof(ActivationHistory), nameof(ActivationHistory.TimeStamp))] = true,
            [(typeof(AutomationChannel), nameof(AutomationChannel.IdentityTokenType))] = true,
            [(typeof(AutomationChannel), nameof(AutomationChannel.IsCurrent))] = true,
            [(typeof(AutomationChannel), nameof(AutomationChannel.MessageSecurityMode))] = true,
            [(typeof(AutomationChannel), nameof(AutomationChannel.NId))] = true,
            [(typeof(AutomationChannel), nameof(AutomationChannel.SecurityPolicy))] = true,
            [(typeof(AutomationNodeInstance), nameof(AutomationNodeInstance.IsCurrent))] = true,
            [(typeof(AutomationNodeInstance), nameof(AutomationNodeInstance.NId))] = true,
            [(typeof(AutomationNodeType), nameof(AutomationNodeType.IsCurrent))] = true,
            [(typeof(AutomationNodeType), nameof(AutomationNodeType.NId))] = true,
            [(typeof(AutomationNodeTypeParameter), nameof(AutomationNodeTypeParameter.DataType))] = true,
            [(typeof(AutomationNodeTypeParameter), nameof(AutomationNodeTypeParameter.IsPersistent))] = true,
            [(typeof(AutomationNodeTypeParameter), nameof(AutomationNodeTypeParameter.IsStatic))] = true,
            [(typeof(AutomationNodeTypeParameter), nameof(AutomationNodeTypeParameter.NId))] = true,
            [(typeof(VersionHistory), nameof(VersionHistory.Version))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(AcquisitionCycle), nameof(AcquisitionCycle.ActivationStatus)),
            (typeof(AutomationChannel), nameof(AutomationChannel.ActivationStatus)),
            (typeof(AutomationNodeInstance), nameof(AutomationNodeInstance.ActivationStatus)),
            (typeof(AutomationNodeInstanceParameter), nameof(AutomationNodeInstanceParameter.TagAspect)),
            (typeof(AutomationNodeType), nameof(AutomationNodeType.ActivationStatus))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(AutomationNodeInstance), nameof(AutomationNodeInstance.Parameters))] = ToChildren(
                nameof(AutomationNodeInstanceParameter.AutomationNodeInstance_Id),
                nameof(AutomationNodeInstanceParameter.AutomationNodeInstance_IsDeleted)),
            [(typeof(AutomationNodeType), nameof(AutomationNodeType.Parameters))] = ToChildren(
                nameof(AutomationNodeTypeParameter.AutomationNodeType_Id),
                nameof(AutomationNodeTypeParameter.AutomationNodeType_IsDeleted)),
            [(typeof(AutomationNodeInstance), nameof(AutomationNodeInstance.AutomationNodeType))] = ToParent(
                nameof(AutomationNodeInstance.AutomationNodeType_Id), nameof(AutomationNodeInstance.AutomationNodeType_IsDeleted)),
            [(typeof(AutomationNodeInstanceParameter), nameof(AutomationNodeInstanceParameter.AutomationNodeInstance))] = ToParent(
                nameof(AutomationNodeInstanceParameter.AutomationNodeInstance_Id), nameof(AutomationNodeInstanceParameter.AutomationNodeInstance_IsDeleted)),
            [(typeof(AutomationNodeInstanceParameter), nameof(AutomationNodeInstanceParameter.AutomationNodeTypeParameter))] = ToParent(
                nameof(AutomationNodeInstanceParameter.AutomationNodeTypeParameter_Id), nameof(AutomationNodeInstanceParameter.AutomationNodeTypeParameter_IsDeleted)),
            [(typeof(AutomationNodeType), nameof(AutomationNodeType.AutomationNodeInstances))] = ToChildren(
                nameof(AutomationNodeInstance.AutomationNodeType_Id), nameof(AutomationNodeInstance.AutomationNodeType_IsDeleted)),
            [(typeof(AutomationNodeTypeParameter), nameof(AutomationNodeTypeParameter.AutomationNodeType))] = ToParent(
                nameof(AutomationNodeTypeParameter.AutomationNodeType_Id), nameof(AutomationNodeTypeParameter.AutomationNodeType_IsDeleted)),
            [(typeof(AutomationNodeTypeParameter), nameof(AutomationNodeTypeParameter.AutomationNodeInstanceParameters))] = ToChildren(
                nameof(AutomationNodeInstanceParameter.AutomationNodeTypeParameter_Id), nameof(AutomationNodeInstanceParameter.AutomationNodeTypeParameter_IsDeleted))
        };
}
