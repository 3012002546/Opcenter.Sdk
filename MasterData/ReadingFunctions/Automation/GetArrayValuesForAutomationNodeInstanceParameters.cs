using Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.Automation;

/// <summary>
/// Gets the values of the Parameters of Array type belonging to the specified Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class GetArrayValuesForAutomationNodeInstanceParameters
    : ReadingFunctionBase<GetArrayValuesForAutomationNodeInstanceParameters, GetArrayValuesForAutomationNodeInstanceParameters.Request, GetArrayValuesForAutomationNodeInstanceParameters.Response>
{
    private GetArrayValuesForAutomationNodeInstanceParameters()
    {
    }

    /// <summary>
    /// Input parameters for GetArrayValuesForAutomationNodeInstanceParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationNodeInstanceNId">
        /// The natural key identifier of the Automation Node Instance. Maximum length: 255
        /// </param>
        public Request(string automationNodeInstanceNId)
        {
            ArgumentNullException.ThrowIfNull(automationNodeInstanceNId);

            AutomationNodeInstanceNId = automationNodeInstanceNId;
        }

        /// <summary>
        /// The natural key identifier of the Automation Node Instance. Maximum length: 255
        /// </summary>
        public string AutomationNodeInstanceNId { get; }

        /// <summary>
        /// The natural key identifier of the Automation Node Type Parameter. Maximum length: 255
        /// </summary>
        public string? AutomationNodeTypeParameterNId { get; init; }

        /// <summary>
        /// True if the values should be retrieved from the current version of the Automation Node Instance.
        /// </summary>
        public bool? IsCurrent { get; init; }
    }

    /// <summary>
    /// One record returned by GetArrayValuesForAutomationNodeInstanceParameters.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The values of the Parameters of Array type belonging to the specified Automation Node Instance.
        /// </summary>
        public List<ParameterArrayValues>? Values { get; init; }
    }
}
