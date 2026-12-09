namespace Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts;

/// <summary>
/// Specifies if the signature is user-based or role-based.
/// </summary>
public enum SignatureTypeEnum
{
    /// <summary>
    /// The signer must belong to a specific Opcenter Execution Foundation role.
    /// </summary>
    Role,

    /// <summary>
    /// The signer must be a specific UMC user.
    /// </summary>
    SpecificUser
}
