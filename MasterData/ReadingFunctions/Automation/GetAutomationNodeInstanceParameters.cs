namespace Opcenter.Sdk.MasterData.ReadingFunctions.Automation;

/// <summary>
/// Retrieves the Parameters of an Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class GetAutomationNodeInstanceParameters
    : ReadingFunctionBase<GetAutomationNodeInstanceParameters, GetAutomationNodeInstanceParameters.Request, GetAutomationNodeInstanceParameters.Response>
{
    private GetAutomationNodeInstanceParameters()
    {
    }

    /// <summary>
    /// Input parameters for GetAutomationNodeInstanceParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationNodeInstanceNId">
        /// - Maximum length: 255
        /// </param>
        public Request(string automationNodeInstanceNId)
        {
            ArgumentNullException.ThrowIfNull(automationNodeInstanceNId);

            AutomationNodeInstanceNId = automationNodeInstanceNId;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string AutomationNodeInstanceNId { get; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsFromInstance { get; init; }
    }

    /// <summary>
    /// One record returned by GetAutomationNodeInstanceParameters.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.ParameterType? ParameterType { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Address { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.DataType? DataType { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.TagAddressType? AddressType { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ChannelNId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public decimal? Delta { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public long? DeltaValue { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? AcquisitionCycleNId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.TagAcquisitionMode? AcquisitionMode { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.TagSmoothingMode? SmoothingMode { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? DeltaTime { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? AutomationNodeTypeParameterId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? AutomationNodeInstnaceParameterId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsInternal { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsStatic { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsPersistent { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// - Maximum length: Max
        /// </summary>
        public string? ParameterValues { get; init; }
    }
}
