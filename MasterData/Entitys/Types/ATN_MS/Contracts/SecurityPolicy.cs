namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The security policy to be used to establish a secure channel with the OPC UA server.
/// </summary>
public enum SecurityPolicy
{
    /// <summary>
    /// No security algorythm used to establish a secure channel with the OPC UA server.
    /// </summary>
    None,

    /// <summary>
    /// A security algorythm used to establish a secure channel with the OPC UA server.
    /// </summary>
    Basic128Rsa15,

    /// <summary>
    /// A security algorythm A security algorythm used to establish a secure channel with the OPC UA server.
    /// </summary>
    Basic256,

    /// <summary>
    /// A security algorythm A security algorythm used to establish a secure channel with the OPC UA server.
    /// </summary>
    Basic256Sha256
}
