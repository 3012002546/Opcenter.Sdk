namespace Opcenter.Sdk.Apps.PICore.Commands.Parameters;

/// <summary>
/// Represents the Parameter Type of a Production Context Field.
/// </summary>
public sealed class ProductionContextFieldParameterType
{
    /// <summary>
    /// Creates the ProductionContextFieldParameterType payload with its required fields.
    /// </summary>
    /// <param name="nId">
    /// The Opcenter NId value.
    /// </param>
    /// <param name="fieldValue">
    /// The Opcenter FieldValue value.
    /// </param>
    public ProductionContextFieldParameterType(string nId, string fieldValue)
    {
        ArgumentNullException.ThrowIfNull(nId);
        NId = nId;
        ArgumentNullException.ThrowIfNull(fieldValue);
        FieldValue = fieldValue;
    }

    /// <summary>
    /// The natural key identifier of the Production Context Field. Maximum length is Max.
    /// </summary>
    public string NId { get; init; }

    /// <summary>
    /// The actual value of the Production Context Field. Maximum length is 255.
    /// </summary>
    public string FieldValue { get; init; }
}
