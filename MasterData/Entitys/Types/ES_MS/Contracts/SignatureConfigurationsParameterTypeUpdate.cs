namespace Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts;

/// <summary>
/// A tuple used to modify a Signature Configuration.
/// </summary>
public class SignatureConfigurationsParameterTypeUpdate
{
    /// <summary>
    /// Specifies if the signature is user- or role-based.
    /// </summary>
    public SignatureTypeEnum? SignatureConfigurationType { get; set; }

    /// <summary>
    /// Specifies either the UMC user identifier or the Opcenter Execution Foundation Role identifier. Maximum
    /// length: 255
    /// </summary>
    public string? Signer { get; set; }

    /// <summary>
    /// Defines the reason that will be required at runtime for a signature. Maximum length: 255
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// Defines if it is mandatory to provide a comment at runtime.
    /// </summary>
    public bool? IsCommentMandatory { get; set; }

    /// <summary>
    /// The primary key identifier of the Signature Configuration.
    /// </summary>
    public Guid Id { get; set; }
}
