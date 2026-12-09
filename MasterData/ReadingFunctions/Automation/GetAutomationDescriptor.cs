namespace Opcenter.Sdk.MasterData.ReadingFunctions.Automation;

/// <summary>
/// Returns a json descriptor for the parameters of Automation Node Type or Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class GetAutomationDescriptor
    : ReadingFunctionBase<GetAutomationDescriptor, GetAutomationDescriptor.Request, GetAutomationDescriptor.Response>
{
    private GetAutomationDescriptor()
    {
    }

    /// <summary>
    /// Input parameters for GetAutomationDescriptor.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationEntityType">
        /// The Automation entitiy type : 0 - Automation Node Type and 1 - Automation Node Instance Range:
        /// from 0 to 1
        /// </param>
        /// <param name="nId">
        /// The natural key identifier of the Automation Node Type or Automation Node Instance. Maximum
        /// length: 255
        /// </param>
        public Request(int automationEntityType, string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            AutomationEntityType = automationEntityType;
            NId = nId;
        }

        /// <summary>
        /// The Automation entitiy type : 0 - Automation Node Type and 1 - Automation Node Instance Range:
        /// from 0 to 1
        /// </summary>
        public int AutomationEntityType { get; }

        /// <summary>
        /// The natural key identifier of the Automation Node Type or Automation Node Instance. Maximum
        /// length: 255
        /// </summary>
        public string NId { get; }
    }

    /// <summary>
    /// One record returned by GetAutomationDescriptor.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The descriptor of the parameters of either Automation Node Type or Automation Node Instance.
        /// Maximum length: 255
        /// </summary>
        public string? Descriptor { get; init; }
    }
}
