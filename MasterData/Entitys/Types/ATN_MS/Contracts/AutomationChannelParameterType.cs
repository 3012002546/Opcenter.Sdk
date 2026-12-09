namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// Definition of the Automation Channel properties
/// </summary>
public class AutomationChannelParameterType
{
    /// <summary>
    /// The natural key identifier of the Automation Channel. The only characters supported are alphanumeric
    /// and underscore. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Automation Channel. The only characters supported are alphanumeric and
    /// underscore. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The type of the connection.
    /// </summary>
    public ConnectionFamilyType ConnectionType { get; set; }

    /// <summary>
    /// The URL addresses of the server endpoints to be used to establish the connection.
    /// </summary>
    public List<string> Addresses { get; set; } = null!;

    /// <summary>
    /// The Username for the authentication on the OPC UA Server. Maximum length: 255
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// The Password for the authentication on the OPC UA Server. Maximum length: 255
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// The security policy to be used to establish a secure channel with the OPC UA server
    /// </summary>
    public SecurityPolicy SecurityPolicy { get; set; }

    /// <summary>
    /// The message security modes to be used to establish a secure channel with the OPC UA server.
    /// </summary>
    public MessageSecurityMode MessageSecurityMode { get; set; }

    /// <summary>
    /// The time interval (in seconds) to establish a connection to the server.
    /// </summary>
    public int? ReconnectTime { get; set; }

    /// <summary>
    /// The activation status of the Automation Channel.
    /// </summary>
    public ActivationStatusParameterType? ActivationStatus { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The family type of the connection.
    /// </summary>
    public ConnectionFamilyType? ConnectionFamilyType { get; set; }

    /// <summary>
    /// The types of user authentication supported by the OPC UA server.
    /// </summary>
    public IdentityTokenType IdentityTokenType { get; set; }

    /// <summary>
    /// Definition of the Time Stamp source.
    /// </summary>
    public TimeStampMode? TimeStampMode { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The configured access point to be used. It is
    /// used by the system to determine the local connection parameters. Maximum length: 255
    /// </summary>
    public string? AccessPoint { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The Rack number of the configured device. Range:
    /// from 0 to 255
    /// </summary>
    public short? Rack { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The Slot number of the configured device. Range:
    /// from 0 to 255
    /// </summary>
    public short? Slot { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. Flag indicating whether the device must send
    /// data to the client (True) or whether the client must poll the device to receive data (False)
    /// </summary>
    public bool? CyclicReadService { get; set; }

    /// <summary>
    /// The Automation Gateway Server certificates.
    /// </summary>
    public List<byte[]>? ServerCertificates { get; set; }

    /// <summary>
    /// The failover mode for a redundant server set.
    /// </summary>
    public ServerRedundancyFailoverMode? ServerRedundancyFailoverMode { get; set; }
}
