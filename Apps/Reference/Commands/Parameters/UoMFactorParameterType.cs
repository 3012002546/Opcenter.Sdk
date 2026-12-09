namespace Opcenter.Sdk.Apps.Reference.Commands.Parameters;

/// <summary>
/// Represents a UoM Factor in terms of its conversion formula parameters.
/// </summary>
public sealed class UoMFactorParameterType
{
    /// <summary>
    /// Multiplication factor used in the conversion formula.
    /// </summary>
    public decimal? K0Multiplier { get; init; }

    /// <summary>
    /// Multiplication factor used in the conversion formula.
    /// </summary>
    public decimal? K1Multiplier { get; init; }

    /// <summary>
    /// Exponent parameter used in the conversion formula.
    /// </summary>
    public short? Exponent { get; init; }

    /// <summary>
    /// Addend parameter used in the conversion formula.
    /// </summary>
    public decimal? Addend { get; init; }
}
