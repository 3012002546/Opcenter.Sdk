namespace Opcenter.Sdk.MasterData.ReadingFunctions.BPFlow;

/// <summary>
/// Returns a json descriptor for the Input Parameters of StartNewWorkProcess Custom Action
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class GetStartNewWorkProcessDescriptor
    : ReadingFunctionBase<GetStartNewWorkProcessDescriptor, GetStartNewWorkProcessDescriptor.Request, GetStartNewWorkProcessDescriptor.Response>
{
    private GetStartNewWorkProcessDescriptor()
    {
    }

    /// <summary>
    /// Input parameters for GetStartNewWorkProcessDescriptor.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="processDefinitionNId">
        /// - Maximum length: 255
        /// </param>
        /// <param name="processDefinitionRevision">
        /// - Maximum length: 255
        /// </param>
        public Request(string processDefinitionNId, string processDefinitionRevision)
        {
            ArgumentNullException.ThrowIfNull(processDefinitionNId);
            ArgumentNullException.ThrowIfNull(processDefinitionRevision);

            ProcessDefinitionNId = processDefinitionNId;
            ProcessDefinitionRevision = processDefinitionRevision;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string ProcessDefinitionRevision { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ProcessContextDefinitionNId { get; init; }
    }

    /// <summary>
    /// One record returned by GetStartNewWorkProcessDescriptor.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// - Maximum length: Max
        /// </summary>
        public string? Descriptor { get; init; }
    }
}
