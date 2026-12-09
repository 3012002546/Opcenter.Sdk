using Opcenter.Sdk.OperationalData.Entitys.Types.Foundation;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.ProductionHistory_OP.Contracts;

/// <summary>
/// Represents the PHRRecordType value used by Opcenter.
/// </summary>
public class PHRRecordType
{
    /// <summary>
    /// The Opcenter PHRKey input field. Maximum length: 255.
    /// </summary>
    public string? PHRKey { get; set; }

    /// <summary>
    /// The Opcenter PHRValue input field. Maximum length: 255.
    /// </summary>
    public string? PHRValue { get; set; }

    /// <summary>
    /// The Opcenter PHRValueType input field.
    /// </summary>
    public PrimitiveTypes? PHRValueType { get; set; }
}
