namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Retrieve main properties of the InspectionDefinition of a specified MaterialRequirement of
/// WorkOrderOperation
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkOrderOperationMaterialInspectionDefinitions
    : ReadingFunctionBase<RF_GetWorkOrderOperationMaterialInspectionDefinitions, RF_GetWorkOrderOperationMaterialInspectionDefinitions.Request, RF_GetWorkOrderOperationMaterialInspectionDefinitions.Response>
{
    private RF_GetWorkOrderOperationMaterialInspectionDefinitions()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkOrderOperationMaterialInspectionDefinitions.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? WorkOrderOperationMaterialRequirementId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkOrderOperationMaterialInspectionDefinitions.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Id { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Frequency { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public decimal? FrequencyValue { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public int? SampleSize { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionNId { get; init; }

        /// <summary>
        /// - Maximum length: 128.
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? SampleType { get; init; }

        /// <summary>
        /// - Maximum length: 128.
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? SampleQuantity { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? TimeBasedScheduleMode { get; init; }
    }
}
