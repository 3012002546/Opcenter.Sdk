namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The types of user authentication supported by the OPC UA server.
/// </summary>
public enum IdentityTokenType
{
    /// <summary>
    /// No user details are given.
    /// </summary>
    Anonymous,

    /// <summary>
    /// The Username and the password is required
    /// </summary>
    UsernamePassword
}
