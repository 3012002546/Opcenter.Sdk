using PIProcessDefinition_ParametersCatalogue = Opcenter.Sdk.Librarys.PICore_MS.Entities.ParametersCatalogue;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the PIProcessDefinition App.
/// </summary>
public static class PIProcessDefinitionApp
{
    /// <summary>
    /// Queries the PIProcessDefinition_ParametersCatalogue entity set.
    /// </summary>
    public static ODataEntitySet<PIProcessDefinition_ParametersCatalogue> ParametersCatalogues { get; } = new(OpcenterApps.PIProcessDefinition, nameof(PIProcessDefinition_ParametersCatalogue));
}
