using Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.Automation;

/// <summary>
/// Browse the OPC UA Nodes from a root node.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class BrowseOpcUaNodes
    : ReadingFunctionBase<BrowseOpcUaNodes, BrowseOpcUaNodes.Request, BrowseOpcUaNodes.Response>
{
    private BrowseOpcUaNodes()
    {
    }

    /// <summary>
    /// Input parameters for BrowseOpcUaNodes.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationChannelInfo">
        /// -
        /// </param>
        public Request(
            Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts.AutomationChannelInfoParameterType automationChannelInfo)
        {
            ArgumentNullException.ThrowIfNull(automationChannelInfo);

            AutomationChannelInfo = automationChannelInfo;
        }

        /// <summary>
        /// -
        /// </summary>
        public OpcUaNodeInformationParameterType? Node { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public AutomationChannelInfoParameterType AutomationChannelInfo { get; }

        /// <summary>
        /// The natural key identifier of the Automation Channel. The only characters supported are
        /// alphanumeric and underscore. Maximum length: 255
        /// </summary>
        public string? AutomationChannelNId { get; init; }
    }

    /// <summary>
    /// One record returned by BrowseOpcUaNodes.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public List<OpcUaNodeInformationParameterType>? Nodes { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? ConnectionSucceeded { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? ErrorMessage { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public long? ErrorCode { get; init; }
    }
}
