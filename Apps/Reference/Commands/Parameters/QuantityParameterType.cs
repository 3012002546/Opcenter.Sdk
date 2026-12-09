namespace Opcenter.Sdk.Apps.Reference.Commands.Parameters;

/// <summary>
/// Describes a quantity in terms of value (decimal) and Unit of Measure.
/// </summary>
public sealed class QuantityParameterType
{
    /// <summary>
    /// The natural key identifier of the Unit of Measure. Maximum length is 255.
    /// </summary>
    public string? UoMNId { get; init; }

    /// <summary>
    /// The value of the quantity.
    /// </summary>
    public decimal? QuantityValue { get; init; }
}
