using Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.Automation;

/// <summary>
/// Finds the hierarchy of an OPC UA Node.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class FindNodeHierarchy
    : ReadingFunctionBase<FindNodeHierarchy, FindNodeHierarchy.Request, FindNodeHierarchy.Response>
{
    private FindNodeHierarchy()
    {
    }

    /// <summary>
    /// Input parameters for FindNodeHierarchy.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nodeAddressType">
        /// The type of the OPC UA Node. Maximum length: 255
        /// </param>
        /// <param name="automationChannelInfo">
        /// The information of the bound Automation Channel.
        /// </param>
        /// <param name="nodeAddress">
        /// The address of the OPC UA Node. Maximum length: 255
        /// </param>
        public Request(
            string nodeAddressType,
            Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts.AutomationChannelInfoParameterType automationChannelInfo,
            string nodeAddress)
        {
            ArgumentNullException.ThrowIfNull(nodeAddressType);
            ArgumentNullException.ThrowIfNull(automationChannelInfo);
            ArgumentNullException.ThrowIfNull(nodeAddress);

            NodeAddressType = nodeAddressType;
            AutomationChannelInfo = automationChannelInfo;
            NodeAddress = nodeAddress;
        }

        /// <summary>
        /// The type of the OPC UA Node. Maximum length: 255
        /// </summary>
        public string NodeAddressType { get; }

        /// <summary>
        /// The information of the bound Automation Channel.
        /// </summary>
        public AutomationChannelInfoParameterType AutomationChannelInfo { get; }

        /// <summary>
        /// The natural key identifier of the Automation Channel. The only characters supported are
        /// alphanumeric and underscore. Maximum length: 255
        /// </summary>
        public string? AutomationChannelNId { get; init; }

        /// <summary>
        /// The address of the OPC UA Node. Maximum length: 255
        /// </summary>
        public string NodeAddress { get; }
    }

    /// <summary>
    /// One record returned by FindNodeHierarchy.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Defines the Hierarchy of the OPC UA Node.
        /// </summary>
        public List<OpcUaNodeInformationParameterType>? NodeHierarchy { get; init; }

        /// <summary>
        /// Indicates whether the connection is succeeded.
        /// </summary>
        public bool? ConnectionSucceeded { get; init; }

        /// <summary>
        /// Defines the error message on failure. Maximum length: 255
        /// </summary>
        public string? ErrorMessage { get; init; }

        /// <summary>
        /// Defines the error code on failure.
        /// </summary>
        public long? ErrorCode { get; init; }
    }
}
