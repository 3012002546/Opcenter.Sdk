using Opcenter.Sdk.Librarys.ATN_MS.Reading;

namespace Opcenter.Sdk.Librarys.ATN_MS.Entities;

/// <summary>
/// Defines an Automation Channel,through which the Automation Node Instances connect to the field.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public class AutomationChannel : Entity<AutomationChannel>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool? IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Automation Channel. The only characters supported are alphanumeric
    /// and underscore. Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Automation Channel. The only characters supported are alphanumeric and
    /// underscore.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The URL address of the server endpoint to be used to establish the connection. Maximum length: Max
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// The Username for the authentication on the OPC UA Server. Maximum length: 255
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// The Password for the authentication on the OPC UA Server. Maximum length: 255
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// The time interval (in seconds) to establish a connection to the server. Default: 0
    /// </summary>
    public int? ReconnectTime { get; set; }

    /// <summary>
    /// The activation status of the Automation Channel.
    /// </summary>
    public ActivationStatus_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types? ActivationStatus { get; set; }

    /// <summary>
    /// Defines the source of the Time Stamp
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.TimeStampMode? TimeStampMode { get; set; }

    /// <summary>
    /// The Automation Gateway Server certificate. Maximum length: 1048576
    /// </summary>
    public byte[]? ServerCertificate { get; set; }

    /// <summary>
    /// The failover mode for a redundant server set. Default: None
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.ServerRedundancyFailoverMode? ServerRedundancyFailoverMode { get; set; }

    /// <summary>
    /// The security policy to be used to establish a secure channel with the OPC UA server Default: None
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.SecurityPolicy? SecurityPolicy { get; set; }

    /// <summary>
    /// The message security modes to be used to establish a secure channel with the OPC UA server. Default:
    /// None
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.MessageSecurityMode? MessageSecurityMode { get; set; }

    /// <summary>
    /// The types of user authentication supported by the OPC UA server. Default: Anonymous
    /// </summary>
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.IdentityTokenType? IdentityTokenType { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The family type of the connection.
    /// </summary>
    [PublishedIn(OpcenterApps.WIForOPCUA)]
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.ConnectionFamilyType? ConnectionFamilyType { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The configured access point to be used. It is
    /// used by the system to determine the local connection parameters. Maximum length: 255
    /// </summary>
    [PublishedIn(OpcenterApps.WIForOPCUA)]
    public string? AccessPoint { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The Rack number of the configured device. Range:
    /// from 0 to 255
    /// </summary>
    [PublishedIn(OpcenterApps.WIForOPCUA)]
    public short? Rack { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The Slot number of the configured device. Range:
    /// from 0 to 255
    /// </summary>
    [PublishedIn(OpcenterApps.WIForOPCUA)]
    public short? Slot { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. Flag indicating whether the device must send
    /// data to the client (True) or whether the client must poll the device to receive data (False)
    /// </summary>
    [PublishedIn(OpcenterApps.WIForOPCUA)]
    public bool? CyclicReadService { get; set; }

    /// <summary>
    /// This property is obsolete and cannot be used anymore. The type of the connection. Default: OPCUA
    /// </summary>
    [PublishedIn(OpcenterApps.WIForOPCUA)]
    public global::Opcenter.Sdk.Librarys.ATN_MS.Reading.ConnectionType? ConnectionType { get; set; }
}
