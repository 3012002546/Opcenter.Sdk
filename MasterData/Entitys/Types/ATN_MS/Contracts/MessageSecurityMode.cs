namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The message security modes to be used to establish a secure channel with the OPC UA server.
/// </summary>
public enum MessageSecurityMode
{
    /// <summary>
    /// None.
    /// </summary>
    None,

    /// <summary>
    /// This security level ensures the authenticity of the user and protects the data.
    /// </summary>
    Sign,

    /// <summary>
    /// This security level ensures the authenticity of the user, protects and encrypts the data.
    /// </summary>
    SignAndEncrypt
}
