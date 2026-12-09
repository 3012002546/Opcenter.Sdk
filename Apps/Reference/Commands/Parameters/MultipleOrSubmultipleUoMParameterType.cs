namespace Opcenter.Sdk.Apps.Reference.Commands.Parameters;

/// <summary>
/// Represents a multiple/submultiple of a Base Unit of Measure in terms of natural key identifier,
/// name, description and parameters of the conversion formula.
/// </summary>
public sealed class MultipleOrSubmultipleUoMParameterType
{
    /// <summary>
    /// The natural key identifier of the multiple or submultiple of the Base Unit of Measure.Maximum
    /// length: 255.
    /// </summary>
    public string? NId { get; init; }

    /// <summary>
    /// Multiplication factor used in the conversion formula.
    /// </summary>
    public decimal? K0Multiplier { get; init; }

    /// <summary>
    /// Multiplication factor used in the conversion formula.
    /// </summary>
    public decimal? K1Multiplier { get; init; }

    /// <summary>
    /// Addend parameter used in the conversion formula.
    /// </summary>
    public decimal? Addend { get; init; }

    /// <summary>
    /// Exponent parameter used in the conversion formula.
    /// </summary>
    public short? Exponent { get; init; }

    /// <summary>
    /// The name of the multiple or submultiple of the Base Unit of Measure. Maximum length is 255.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The additional information on the multiple or submultiple of the Base Unit of Measure.Maximum
    /// length: 512.
    /// </summary>
    public string? Description { get; init; }
}
