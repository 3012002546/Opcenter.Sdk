using Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.Automation;

/// <summary>
/// Gets the values of the Parameters of Array type belonging to the specified Automation Node Type.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class GetArrayValuesForAutomationNodeTypeParameters
    : ReadingFunctionBase<GetArrayValuesForAutomationNodeTypeParameters, GetArrayValuesForAutomationNodeTypeParameters.Request, GetArrayValuesForAutomationNodeTypeParameters.Response>
{
    private GetArrayValuesForAutomationNodeTypeParameters()
    {
    }

    /// <summary>
    /// Input parameters for GetArrayValuesForAutomationNodeTypeParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationNodeTypeNId">
        /// The natural key identifier of the Automation Node Type. Maximum length: 255
        /// </param>
        public Request(string automationNodeTypeNId)
        {
            ArgumentNullException.ThrowIfNull(automationNodeTypeNId);

            AutomationNodeTypeNId = automationNodeTypeNId;
        }

        /// <summary>
        /// The natural key identifier of the Automation Node Type. Maximum length: 255
        /// </summary>
        public string AutomationNodeTypeNId { get; }

        /// <summary>
        /// True if the values should be retrieved from the current version of the Automation Node Type.
        /// </summary>
        public bool? IsCurrent { get; init; }
    }

    /// <summary>
    /// One record returned by GetArrayValuesForAutomationNodeTypeParameters.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The values of the Parameters of Array type belonging to the specified Automation Node Type.
        /// </summary>
        public List<ParameterArrayValues>? Values { get; init; }
    }
}
