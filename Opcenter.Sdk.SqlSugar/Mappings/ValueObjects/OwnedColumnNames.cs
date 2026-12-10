using ActivationStatus = Opcenter.Sdk.Librarys.ATN_MS.Reading.ActivationStatus_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types;
using BatchHeaderInfo = Opcenter.Sdk.Librarys.Read_Chn.Contracts.BatchHeaderInfo;
using MasterRecipeHeader = Opcenter.Sdk.Librarys.Read_Chn.Reading.BatchHeaderInfo_Siemens_SimaticIT_UAPI_MasterData_Read_Chn_MSModel_Types;
using ScenarioConfigurationValue = Opcenter.Sdk.Librarys.ES_MS.Reading.ScenarioConfigurationValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types;
using DesignValueType = Opcenter.Sdk.Librarys.BPF_MS.Reading.DesignValueType_Siemens_SimaticIT_MasterData_BPF_MS_MSModel_Types;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;
using SignalRuleStatus = Opcenter.Sdk.Librarys.SGN_MS.Reading.SignalRuleStatus_Siemens_SimaticIT_MasterData_SGN_MS_MSModel_Types;
using SignerValueType = Opcenter.Sdk.Librarys.ES_MS.Reading.SignerValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types;
using TagAspect = Opcenter.Sdk.Librarys.ATN_MS.Reading.TagAspectType_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types;
using TaskFlowType = Opcenter.Sdk.Librarys.TSK_OP.Reading.TaskFlowType_Siemens_SimaticIT_OperationalData_TSK_OP_OPModel_Types;
using WorkInstructionDesignValueType = Opcenter.Sdk.Librarys.WI_MS.Reading.WorkInstructionDesignValueType_Siemens_SimaticIT_MasterData_WI_MS_MSModel_Types;

namespace Opcenter.Sdk.SqlSugar.Mappings.ValueObjects;

/// <summary>
/// Stores the shared column conventions for verified Opcenter value objects.
/// </summary>
internal static class OwnedColumnNames
{
    private static readonly string[] BatchHeaderMembers =
    {
        nameof(BatchHeaderInfo.PCellName),
        nameof(BatchHeaderInfo.Handle),
        nameof(BatchHeaderInfo.Name),
        nameof(BatchHeaderInfo.Version)
    };

    // EXPR schema export, Sheet3. These value objects use the member name followed by the owning property.
    private static readonly IReadOnlyDictionary<Type, (string DefaultOwner, string[] Members)> Mappings =
        new Dictionary<Type, (string, string[])>
        {
            [typeof(ActivationStatus)] = ("ActivationStatus", new[]
            {
                nameof(ActivationStatus.Activated),
                nameof(ActivationStatus.ConfirmedOn),
                nameof(ActivationStatus.Dirty),
                nameof(ActivationStatus.Dismissed),
                nameof(ActivationStatus.Ready)
            }),
            [typeof(TagAspect)] = ("TagAspect", new[]
            {
                nameof(TagAspect.AcquisitionCycleNId),
                nameof(TagAspect.AcquisitionMode),
                nameof(TagAspect.Address),
                nameof(TagAspect.AddressType),
                nameof(TagAspect.ChannelNId),
                nameof(TagAspect.Delta),
                nameof(TagAspect.DeltaValue),
                nameof(TagAspect.SmoothingMode)
            }),
            [typeof(BatchHeaderInfo)] = ("Header", BatchHeaderMembers),
            [typeof(MasterRecipeHeader)] = ("Header", BatchHeaderMembers),
            [typeof(ScenarioConfigurationValue)] = ("ScenarioConfiguration", new[]
            {
                nameof(ScenarioConfigurationValue.NId),
                nameof(ScenarioConfigurationValue.ActionLabel)
            }),
            [typeof(DesignValueType)] = ("Design", new[] { nameof(DesignValueType.Model) }),
            [typeof(SignerValueType)] = ("Signer", new[]
            {
                nameof(SignerValueType.FullName),
                nameof(SignerValueType.Id),
                nameof(SignerValueType.Name),
                nameof(SignerValueType.Type)
            }),
            [typeof(SignalRuleStatus)] = ("ConfigurationStatus", new[]
            {
                nameof(SignalRuleStatus.Deployed),
                nameof(SignalRuleStatus.Dirty),
                nameof(SignalRuleStatus.Dismissed),
                nameof(SignalRuleStatus.Ready),
                nameof(SignalRuleStatus.StartedOn)
            }),
            [typeof(TaskFlowType)] = ("TaskFlow", new[]
            {
                nameof(TaskFlowType.ContinueOnFailure),
                nameof(TaskFlowType.ContinueOnSuccess),
                nameof(TaskFlowType.IterationGroupId),
                nameof(TaskFlowType.MaxIterations),
                nameof(TaskFlowType.Sequence),
                nameof(TaskFlowType.TaskFlow)
            }),
            [typeof(QuantityType)] = ("Quantity", new[] { nameof(QuantityType.QuantityValue), nameof(QuantityType.UoMNId) }),
            [typeof(StatusType)] = ("Status", new[] { nameof(StatusType.StateMachineNId), nameof(StatusType.StatusNId) }),
            [typeof(WorkInstructionDesignValueType)] = ("Design", new[] { nameof(WorkInstructionDesignValueType.Model) }),
        };

    internal static string? Find(Type valueType, string propertyName, string? ownerPropertyName = null)
    {
        if (!Mappings.TryGetValue(valueType, out var mapping) || !mapping.Members.Contains(propertyName))
        {
            return null;
        }

        return propertyName + "." + (ownerPropertyName ?? mapping.DefaultOwner);
    }
}
