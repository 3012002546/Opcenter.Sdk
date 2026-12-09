namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Creates an OPC UA Automation Channel entity.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class CreateOpcUaAutomationChannel
    : AppCommandBase<CreateOpcUaAutomationChannel, CreateOpcUaAutomationChannel.Request, CreateOpcUaAutomationChannel.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateOpcUaAutomationChannel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateOpcUaAutomationChannel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Automation Channel. The only characters supported are
        /// alphanumeric and underscore. Maximum length: 255
        /// </param>
        /// <param name="addresses">
        /// The server endpoint URL addresses to be used to establish the connection.
        /// </param>
        /// <param name="identityTokenType">
        /// The types of user authentication supported by the OPC UA server.
        /// </param>
        public Request(
            string nId,
            List<string> addresses,
            Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.IdentityTokenType identityTokenType)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(addresses);

            NId = nId;
            Addresses = addresses;
            IdentityTokenType = identityTokenType;
        }

        /// <summary>
        /// The natural key identifier of the Automation Channel. The only characters supported are
        /// alphanumeric and underscore. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Automation Channel. The only characters supported are alphanumeric and
        /// underscore. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The server endpoint URL addresses to be used to establish the connection.
        /// </summary>
        public List<string> Addresses { get; }

        /// <summary>
        /// If IdentityTokenType is set to Username/Password, it represents the username of the authenticated
        /// user. Maximum length: 255
        /// </summary>
        public string? UserName { get; init; }

        /// <summary>
        /// If IdentityTokenType is set to Username/Password, it represents the encrypted password of the
        /// authenticated user. The encryption must be performed via ConfigureAutomationChannel Reading
        /// Function. Maximum length: 255
        /// </summary>
        public string? Password { get; init; }

        /// <summary>
        /// The security policy to be used to establish a secure channel with the OPC UA server.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.SecurityPolicy? SecurityPolicy { get; init; }

        /// <summary>
        /// The message security modes to be used to establish a secure channel with the OPC UA server.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.MessageSecurityMode? MessageSecurityMode { get; init; }

        /// <summary>
        /// The time interval (in seconds) to establish a connection to the server.
        /// </summary>
        public int? ReconnectTime { get; init; }

        /// <summary>
        /// The types of user authentication supported by the OPC UA server.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.IdentityTokenType IdentityTokenType { get; }

        /// <summary>
        /// The source of the Time Stamp
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.TimeStampMode? TimeStampMode { get; init; }

        /// <summary>
        /// The Automation Gateway Server certificates.
        /// </summary>
        public List<byte[]>? ServerCertificates { get; init; }

        /// <summary>
        /// The failover mode for a redundant server set.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts.ServerRedundancyFailoverMode? ServerRedundancyFailoverMode { get; init; }
    }

    /// <summary>
    /// The result returned by CreateOpcUaAutomationChannel.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Automation Channel.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
