namespace Opcenter.Sdk.OperationalData.ReadingFunctions.Automation;

/// <summary>
/// Retrieves the Parameters of an Automation Node.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class GetAutomationNodeParameters
    : ReadingFunctionBase<GetAutomationNodeParameters, GetAutomationNodeParameters.Request, GetAutomationNodeParameters.Response>
{
    private GetAutomationNodeParameters()
    {
    }

    /// <summary>
    /// Input parameters for GetAutomationNodeParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationNodeNId">
        /// The natural key identifier of the Automation Node. Maximum length: 255
        /// </param>
        public Request(string automationNodeNId)
        {
            ArgumentNullException.ThrowIfNull(automationNodeNId);

            AutomationNodeNId = automationNodeNId;
        }

        /// <summary>
        /// The natural key identifier of the Automation Node. Maximum length: 255
        /// </summary>
        public string AutomationNodeNId { get; }
    }

    /// <summary>
    /// One record returned by GetAutomationNodeParameters.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_OP.Contracts.QualityStatus? QualityStatus { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? QualitySubStatus { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.ParameterType? ParameterType { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.DataType? DataType { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? TimeStamp { get; init; }
    }
}
