using PIInterop_OP = Opcenter.Sdk.Librarys.PIInterop_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the PIInteroperability App.
/// </summary>
public static class PIInteroperabilityApp
{
    /// <summary>
    /// Queries the InteroperabilityData entity set.
    /// </summary>
    public static ODataEntitySet<PIInterop_OP.InteroperabilityData> InteroperabilityData { get; } = new(OpcenterApps.PIInteroperability, nameof(PIInterop_OP.InteroperabilityData));

    /// <summary>
    /// Queries the InteroperabilityDataProperty entity set.
    /// </summary>
    public static ODataEntitySet<PIInterop_OP.InteroperabilityDataProperty> InteroperabilityDataProperties { get; } = new(OpcenterApps.PIInteroperability, nameof(PIInterop_OP.InteroperabilityDataProperty));
}
