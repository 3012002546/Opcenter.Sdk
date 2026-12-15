using Opcenter.Sdk.Librarys.Scale_MS.Contracts;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal static class StandardFacets
{
    internal static void Register()
    {
        RegisterApplicationLogExt();
        RegisterEquipAllocation_MS();
        RegisterEquipAllocation_OP();
        RegisterEquipmentLabeling_MS();
        RegisterEquipmentLabeling_OP();
        RegisterMaterialLabeling_MS();
        RegisterMaterialLabeling_OP();
        RegisterOPCUAHandshake_OP();
        RegisterPICore_MS();
        RegisterPICore_OP();
        RegisterPIEquipment_MS();
        RegisterPIEquipment_OP();
        RegisterPIMaterial_MS();
        RegisterPIMaterial_OP();
        RegisterRead_Chn();
        RegisterSampling_OP();
        RegisterScale_MS();
        RegisterScale_OP();
        RegisterSearchTask_MS();
        RegisterSearchTask_OP();
    }

    private static void RegisterStandard<TFacet>(Action<TFacet, FacetRow> read) where TFacet : Facet, new()
    {
        OpcenterFacets.Register(StandardFacetTypes.GetEntityType<TFacet>(), read);
    }

    private static void RegisterApplicationLogExt()
    {
        RegisterStandard<Librarys.ApplicationLogExt.Facets.ApplicationLogExtension>(
            static (facet, row) =>
            {
                facet.LongMessage = row.Get<string?>("LongMessage_Applic_2135024134");
                facet.OrderNId = row.Get<string?>("OrderNId_Applicati_2026806009");
                facet.WorkOrderNId = row.Get<string?>("WorkOrderNId_Appli_1051972769");
                facet.WorkOrderOperationNId = row.Get<string?>("WorkOrderOperationN_399028416");
                facet.WorkProcessNId = row.Get<string?>("WorkProcessNId_Appl_437768662");
                facet.TaskNId = row.Get<string?>("TaskNId_ApplicationL_33364084");
                facet.MaterialNId = row.Get<string?>("MaterialNId_Applic_2042700594");
                facet.Sequence = row.Get<int?>("Sequence_Applicatio_682716639");
                facet.EquipmentNId = row.Get<string?>("EquipmentNId_Applic_108201845");
                facet.ReasonCode = row.Get<string?>("ReasonCode_Applicat_502600734");
                facet.SampleNId = row.Get<string?>("SampleNId_Applicati_916686561");
                facet.TimeStamp = row.Get<DateTimeOffset?>("TimeStamp_Applicat_1966899605");
                facet.User = row.Get<string?>("User_ApplicationLo_1965817933");
                facet.MTUNId = row.Get<string?>("MTUNId_Application_1077545051");
                facet.LotNId = row.Get<string?>("LotNId_ApplicationL_185683510");
                facet.Direction = row.Get<string?>("Direction_Applicati_652670793");
                facet.Action = row.Get<string?>("Action_ApplicationL_699774499");
                facet.MaterialRevision = row.Get<string?>("MaterialRevision_A_1328681071");
                facet.WorkMasterNId = row.Get<string?>("WorkMasterNId_Appl_1357405048");
                facet.WorkMasterRevision = row.Get<string?>("WorkMasterRevision_1983265801");
                facet.WorkOrderType = row.Get<string?>("WorkOrderType_Appl_2022533165");
            });
    }

    private static void RegisterEquipAllocation_MS()
    {
        RegisterStandard<Librarys.EquipAllocation_MS.Facets.EquipmentAllocationPropertiesConfiguration>(
            static (facet, row) =>
            {
                facet.AllocationStateMachineNId = row.Get<string?>("AllocationStateMachi_26705819");
            });

        RegisterStandard<Librarys.EquipAllocation_MS.Facets.EquipmentAllocationTaskDefinition>(
            static (facet, row) =>
            {
                facet.IsAllocationFromRequirements = row.Get<bool?>("IsAllocationFromReq_867174322");
            });
    }

    private static void RegisterEquipAllocation_OP()
    {
        RegisterStandard<Librarys.EquipAllocation_OP.Facets.EquipmentAllocationProperties>(
            static (facet, row) =>
            {
                facet.AllocatedEntityNId = row.Get<string?>("AllocatedEntityNId_1671019794");
                facet.AllocatedEntityRevision = row.Get<string?>("AllocatedEntityRev_1522857027");
                facet.AllocatedEntityType = row.Get<string?>("AllocatedEntityTyp_2099827469");
                facet.AllocationStateMachineNId = row.Get<string?>("AllocationStateMac_2057028873");
            });

        RegisterStandard<Librarys.EquipAllocation_OP.Facets.EquipmentAllocationTask>(
            static (facet, row) =>
            {
                facet.IsAllocationFromRequirements = row.Get<bool?>("IsAllocationFromRe_2094669285");
            });
    }

    private static void RegisterEquipmentLabeling_MS()
    {
        RegisterStandard<Librarys.EquipmentLabeling_MS.Facets.EquipConfigLabeling>(
            static (facet, row) =>
            {
                facet.Printer = row.Get<string?>("Printer_EquipConfig_834193572");
                facet.DefaultLabelTemplate = row.Get<string?>("DefaultLabelTemplat_430421564");
            });
    }

    private static void RegisterEquipmentLabeling_OP()
    {
        RegisterStandard<Librarys.EquipmentLabeling_OP.Facets.EquipLabeling>(
            static (facet, row) =>
            {
                facet.Printer = row.Get<string?>("Printer_EquipLabel_1084426913");
                facet.DefaultLabelTemplate = row.Get<string?>("DefaultLabelTempla_1883069421");
            });
    }

    private static void RegisterMaterialLabeling_MS()
    {
        RegisterStandard<Librarys.MaterialLabeling_MS.Facets.MaterialLabeling>(
            static (facet, row) =>
            {
                facet.DefaultLabelTemplate = row.Get<string?>("DefaultLabelTempla_1094204880");
                facet.SampleLabelTemplate = row.Get<string?>("SampleLabelTemplate_295710669");
            });
    }

    private static void RegisterMaterialLabeling_OP()
    {
        RegisterStandard<Librarys.MaterialLabeling_OP.Facets.MaterialTrackingUnitAggregateLabeling>(
            static (facet, row) =>
            {
                facet.LabelTemplate = row.Get<string?>("LabelTemplate_Mater_578193726");
            });

        RegisterStandard<Librarys.MaterialLabeling_OP.Facets.MaterialTrackingUnitAggregateTemplateLabeling>(
            static (facet, row) =>
            {
                facet.LabelTemplate = row.Get<string?>("LabelTemplate_Mate_1311714664");
            });
    }

    private static void RegisterOPCUAHandshake_OP()
    {
        RegisterStandard<Librarys.OPCUAHandshake_OP.Facets.OutMsgQueueExtended>(
            static (facet, row) =>
            {
                facet.WorkOrderNId = row.Get<string?>("WorkOrderNId_OutMs_2003531759");
                facet.WorkOrderOperationNId = row.Get<string?>("WorkOrderOperation_1093643252");
            });
    }

    private static void RegisterPICore_MS()
    {
        RegisterStandard<Librarys.PICore_MS.Facets.BillOfMaterialsExtended>(
            static (facet, row) =>
            {
                facet.MaterialGroupNId = row.Get<string?>("MaterialGroupNId_Bi_302214917");
                facet.MaterialNId = row.Get<string?>("MaterialNId_BillOfM_929368437");
                facet.MaterialRevision = row.Get<string?>("MaterialRevision_Bi_100187594");
            });

        RegisterStandard<Librarys.PICore_MS.Facets.ProcessDefinitionParametersMapping>(
            static (facet, row) =>
            {
                facet.ProcessDefinitionNId = row.Get<string?>("ProcessDefinitionN_1484430331");
                facet.ProcessDefinitionRevision = row.Get<string?>("ProcessDefinitionRev_86922014");
                facet.ProcessDefinitionParameterNId = row.Get<string?>("ProcessDefinitionPa_673693143");
            });
    }

    private static void RegisterPICore_OP()
    {
        RegisterStandard<Librarys.PICore_OP.Facets.WorkOrderExtended>(
            static (facet, row) =>
            {
                facet.PlannedStartTime = row.Get<DateTimeOffset?>("PlannedStartTime_W_1465081062");
                facet.PlannedEndTime = row.Get<DateTimeOffset?>("PlannedEndTime_Work_643170049");
                facet.ActualStartTime = row.Get<DateTimeOffset?>("ActualStartTime_Wo_1764370633");
                facet.ActualEndTime = row.Get<DateTimeOffset?>("ActualEndTime_Work_1288523718");
                facet.ActualQuantity = row.GetQuantity(
                    "UoMNId_ActualQuant_1016690246", "QuantityValue_Actua_751002371");
                facet.IsFavourite = row.Get<bool?>("IsFavourite_WorkOr_1004802409");
                facet.SourceWorkOrderNId = row.Get<string?>("SourceWorkOrderNId__457809187");
                facet.WorkMasterNId = row.Get<string?>("WorkMasterNId_WorkO_380259150");
                facet.WorkMasterRevision = row.Get<string?>("WorkMasterRevision_2137289159");
                facet.OrderNId = row.Get<string?>("OrderNId_WorkOrder_2052445548");
                facet.Type = row.Get<string?>("Type_WorkOrderExte_1192338604");
                facet.Priority = row.Get<int?>("Priority_WorkOrder_1093209411");
            });

        RegisterStandard<Librarys.PICore_OP.Facets.WorkOrderOperationExtended>(
            static (facet, row) =>
            {
                facet.ActualStartTime = row.Get<DateTimeOffset?>("ActualStartTime_Wo_1768620685");
                facet.ActualEndTime = row.Get<DateTimeOffset?>("ActualEndTime_Work_1985974042");
                facet.IsInExecutionPropagation = row.Get<bool?>("IsInExecutionPropa_1749894051");
                facet.ActualEquipmentNId = row.Get<string?>("ActualEquipmentNId__815480860");
                facet.PlannedStartTime = row.Get<DateTimeOffset?>("PlannedStartTime_W_2087574194");
                facet.PlannedEndTime = row.Get<DateTimeOffset?>("PlannedEndTime_Wor_1658088037");
                facet.IsPlannable = row.Get<bool?>("IsPlannable_WorkOr_1740249336");
                facet.EstimatedDuration = row.Get<int?>("EstimatedDuration__1986550722");
                facet.WorkMasterOperationNId = row.Get<string?>("WorkMasterOperatio_1257754527");
                facet.SourceWorkMasterNId = row.Get<string?>("SourceWorkMasterNId_847438012");
                facet.SourceWorkMasterRevision = row.Get<string?>("SourceWorkMasterRev_970417145");
            });

        RegisterStandard<Librarys.PICore_OP.Facets.WorkOrderOperationMaterialRequirementExtended>(
            static (facet, row) =>
            {
                facet.BoMNId = row.Get<string?>("BoMNId_WorkOrderOpe_721252737");
                facet.BoMRevision = row.Get<string?>("BoMRevision_WorkOr_1820739846");
                facet.BoMItemNId = row.Get<string?>("BoMItemNId_WorkOrd_1140923116");
                facet.Direction = row.Get<string?>("Direction_WorkOrder_491702267");
                facet.Usage = row.Get<string?>("Usage_WorkOrderOpe_1975392568");
                facet.EquipmentNId = row.Get<string?>("EquipmentNId_WorkO_1085235665");
                facet.EquipmentGraphNId = row.Get<string?>("EquipmentGraphNId__1320553015");
                facet.RequirementTag = row.Get<string?>("RequirementTag_Wor_2077906775");
                facet.Tolerance = row.Get<decimal?>("Tolerance_WorkOrder_336009311");
            });

        RegisterStandard<Librarys.PICore_OP.Facets.WorkProcessParametersMapping>(
            static (facet, row) =>
            {
                facet.ProcessDefinitionNId = row.Get<string?>("ProcessDefinitionNI_226230024");
                facet.ProcessDefinitionRevision = row.Get<string?>("ProcessDefinitionR_1111597641");
            });
    }

    private static void RegisterPIEquipment_MS()
    {
        RegisterStandard<Librarys.PIEquipment_MS.Facets.MaterialBehaviorConfiguration>(
            static (facet, row) =>
            {
                facet.MaterialBehaviorTypeNId = row.Get<string?>("MaterialBehaviorTyp_720604680");
            });

        RegisterStandard<Librarys.PIEquipment_MS.Facets.ProcessAdditionalPropertiesConfiguration>(
            static (facet, row) =>
            {
                facet.MinQuantity = row.Get<decimal?>("MinQuantity_Proces_1041432467");
                facet.MaxQuantity = row.Get<decimal?>("MaxQuantity_Proces_1042439151");
                facet.MinLevel = row.Get<decimal?>("MinLevel_ProcessAdd_484163420");
                facet.MaxLevel = row.Get<decimal?>("MaxLevel_ProcessAd_1975599731");
                facet.Quantity = row.GetQuantity(
                    "UoMNId_Quantity_Pro_640073200", "QuantityValue_Quant_411145206");
                facet.IsSingleLot = row.Get<bool?>("IsSingleLot_Proces_1660477892");
                facet.IsSingleMaterial = row.Get<bool?>("IsSingleMaterial_P_1662092341");
                facet.AllowedMaterialGroupNId = row.Get<string?>("AllowedMaterialGro_1021696445");
                facet.AllowedMaterialNId = row.Get<string?>("AllowedMaterialNId_1447824230");
                facet.MainStateMachineNId = row.Get<string?>("MainStateMachineNI_1702167289");
            });
    }

    private static void RegisterPIEquipment_OP()
    {
        RegisterStandard<Librarys.PIEquipment_OP.Facets.MaterialBehavior>(
            static (facet, row) =>
            {
                facet.MaterialBehaviorTypeNId = row.Get<string?>("MaterialBehaviorTyp_878207478");
            });

        RegisterStandard<Librarys.PIEquipment_OP.Facets.ProcessAdditionalProperties>(
            static (facet, row) =>
            {
                facet.Quantity = row.GetQuantity(
                    "UoMNId_Quantity_Pr_1805591703", "QuantityValue_Quan_1741990785");
                facet.MinQuantity = row.Get<decimal?>("MinQuantity_ProcessA_98951051");
                facet.MaxQuantity = row.Get<decimal?>("MaxQuantity_Proces_1069681166");
                facet.MinLevel = row.Get<decimal?>("MinLevel_ProcessAd_2044059572");
                facet.MaxLevel = row.Get<decimal?>("MaxLevel_ProcessAd_1809746759");
                facet.IsSingleLot = row.Get<bool?>("IsSingleLot_Process_250415844");
                facet.IsSingleMaterial = row.Get<bool?>("IsSingleMaterial_P_1434241861");
                facet.AllowedMaterialNId = row.Get<string?>("AllowedMaterialNId_1218592043");
                facet.AllowedMaterialGroupNId = row.Get<string?>("AllowedMaterialGro_1098704360");
                facet.MainStateMachineNId = row.Get<string?>("MainStateMachineNId_389804351");
            });
    }

    private static void RegisterPIMaterial_MS()
    {
        RegisterStandard<Librarys.PIMaterial_MS.Facets.MaterialPropertyExt>(
            static (facet, row) =>
            {
                facet.PropertyCategory = row.Get<string?>("PropertyCategory_Ma_888757088");
                facet.ERPObject = row.Get<string?>("ERPObject_Material_1229956687");
            });

        RegisterStandard<Librarys.PIMaterial_MS.Facets.ProcessAdditionalProperties>(
            static (facet, row) =>
            {
                facet.Tolerance = row.Get<decimal?>("Tolerance_ProcessAd_102929245");
                facet.Density = row.Get<decimal?>("Density_ProcessAddi_686358712");
                facet.Potency = row.Get<decimal?>("Potency_ProcessAdd_1642594263");
                facet.Validity = row.GetQuantity(
                    "UoMNId_Validity_Pr_1833203624", "QuantityValue_Vali_1474010726");
                facet.UseBefore = row.GetQuantity(
                    "UoMNId_UseBefore_Pr_612231156", "QuantityValue_UseBe_166760737");
                facet.InfiniteCapacity = row.Get<bool?>("InfiniteCapacity_Pr_443690719");
            });
    }

    private static void RegisterPIMaterial_OP()
    {
        RegisterStandard<Librarys.PIMaterial_OP.Facets.MaterialLotProcessAdditionalProperties>(
            static (facet, row) =>
            {
                facet.Density = row.Get<decimal?>("Density_MaterialLot_108055640");
                facet.Potency = row.Get<decimal?>("Potency_MaterialLo_1216741232");
                facet.ExpiryDate = row.Get<DateTimeOffset?>("ExpiryDate_Material_561875593");
                facet.LDU = row.Get<DateTimeOffset?>("LDU_MaterialLotPro_1514761259");
            });
    }

    private static void RegisterRead_Chn()
    {
        RegisterStandard<Librarys.Read_Chn.Facets.FormulaParameterInfo>(
            static (facet, row) =>
            {
                facet.Data = row.Get<byte[]?>("Data_FormulaParame_2132553720");
            });

        RegisterStandard<Librarys.Read_Chn.Facets.MasterRecipeParameterInfo>(
            static (facet, row) =>
            {
                facet.Data = row.Get<byte[]?>("Data_MasterRecipeP_1926806884");
            });
    }

    private static void RegisterSampling_OP()
    {
        RegisterStandard<Librarys.Sampling_OP.Facets.InspectionSampleWithEXPRSample>(
            static (facet, row) =>
            {
                facet.SampleId = row.Get<string?>("SampleId_Inspection_123018035");
            });

        RegisterStandard<Librarys.Sampling_OP.Facets.RecurringTimer>(
            static (facet, row) =>
            {
                facet.TimerId = row.Get<Guid?>("TimerId_RecurringTi_743428799");
                facet.TimerAppName = row.Get<string?>("TimerAppName_Recur_1327196753");
                facet.TimerGroupName = row.Get<string?>("TimerGroupName_Rec_1854555038");
                facet.TimerUniqueName = row.Get<string?>("TimerUniqueName_Re_1842681144");
                facet.TimerStartDate = row.Get<DateTimeOffset?>("TimerStartDate_Recu_344939277");
                facet.TimerEndDate = row.Get<DateTimeOffset?>("TimerEndDate_Recur_1194535606");
            });
    }

    private static void RegisterScale_MS()
    {
        RegisterStandard<Librarys.Scale_MS.Facets.ScaleConfigurationProperties>(
            static (facet, row) =>
            {
                facet.ConnectAdapterName = row.Get<string?>("ConnectAdapterName_1227741989");
                facet.ConnectChannelSource = row.Get<string?>("ConnectChannelSourc_236588512");
                facet.ConnectChannelSourcePort = row.Get<string?>("ConnectChannelSour_1113073537");
                facet.ScaleType = row.Get<ScaleTypes?>("ScaleType_ScaleConfig_5844952");
            });
    }

    private static void RegisterScale_OP()
    {
        RegisterStandard<Librarys.Scale_OP.Facets.ScaleProperties>(
            static (facet, row) =>
            {
                facet.ConnectAdapterName = row.Get<string?>("ConnectAdapterName_2029877009");
                facet.ConnectChannelSource = row.Get<string?>("ConnectChannelSourc_219229858");
                facet.ConnectChannelSourcePort = row.Get<string?>("ConnectChannelSour_1367664434");
                facet.ScaleType = row.Get<ScaleTypes?>("ScaleType_ScaleProp_340540134");
            });
    }

    private static void RegisterSearchTask_MS()
    {
        RegisterStandard<Librarys.SearchTask_MS.Facets.SearchTaskDefinition>(
            static (facet, row) =>
            {
                facet.MaxHitsAllowed = row.Get<int?>("MaxHitsAllowed_Sear_462624988");
                facet.PageSize = row.Get<int?>("PageSize_SearchTask_430609787");
                facet.SearchBarVisible = row.Get<bool?>("SearchBarVisible_S_1794362933");
                facet.SearchProvider = row.Get<string?>("SearchProvider_Sear_865765652");
            });
    }

    private static void RegisterSearchTask_OP()
    {
        RegisterStandard<Librarys.SearchTask_OP.Facets.SearchTask>(
            static (facet, row) =>
            {
                facet.MaxHitsAllowed = row.Get<int?>("MaxHitsAllowed_Sear_287273346");
                facet.PageSize = row.Get<int?>("PageSize_SearchTas_2064144491");
                facet.SearchBarVisible = row.Get<bool?>("SearchBarVisible_Se_465760890");
                facet.SearchProvider = row.Get<string?>("SearchProvider_Sea_1379658758");
            });
    }
}
