using PRM_MS = Opcenter.Sdk.Librarys.PRM_MS.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Personnel App.
/// </summary>
public static class PersonnelApp
{
    /// <summary>
    /// Queries the PersonGroup entity set.
    /// </summary>
    public static ODataEntitySet<PRM_MS.PersonGroup> PersonGroups { get; } = new(OpcenterApps.Personnel, nameof(PRM_MS.PersonGroup));

    /// <summary>
    /// Queries the PersonGroupSegregationTag entity set.
    /// </summary>
    public static ODataEntitySet<PRM_MS.PersonGroupSegregationTag> PersonGroupSegregationTags { get; } = new(OpcenterApps.Personnel, nameof(PRM_MS.PersonGroupSegregationTag));

    /// <summary>
    /// Queries the Person entity set.
    /// </summary>
    public static ODataEntitySet<PRM_MS.Person> Persons { get; } = new(OpcenterApps.Personnel, nameof(PRM_MS.Person));

    /// <summary>
    /// Queries the PersonSegregationTag entity set.
    /// </summary>
    public static ODataEntitySet<PRM_MS.PersonSegregationTag> PersonSegregationTags { get; } = new(OpcenterApps.Personnel, nameof(PRM_MS.PersonSegregationTag));
}
