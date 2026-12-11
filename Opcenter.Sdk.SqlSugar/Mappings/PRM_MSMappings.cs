using Opcenter.Sdk.Librarys.PRM_MS.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PRM_MSMappings : StandardEntityMappings
{
    private const string PersonTable = "dbo.Person_Siemens_Sima_950534528";
    private const string PersonGroupTable = "dbo.PersonGroup_Siemens_852389223";

    private static readonly AssociationTable PersonGroups = new(
        typeof(PersonGroupLink),
        "dbo.Person-To-PersonGro_695832532",
        new(PersonTable,
            nameof(PersonGroupLink.Person_Id),
            nameof(PersonGroupLink.Person_IsDeleted)),
        new(PersonGroupTable,
            nameof(PersonGroupLink.PersonGroup_Id),
            nameof(PersonGroupLink.PersonGroup_IsDeleted)));

    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(PersonGroupLink)] = PersonGroups.Table,
        [typeof(Person)] = PersonTable,
        [typeof(PersonGroup)] = PersonGroupTable,
        [typeof(PersonGroupSegregationTag)] = "dbo.PersonGroupSegregat_119842726",
        [typeof(PersonSegregationTag)] = "dbo.PersonSegregationT_1290519145"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Person), nameof(Person.NId))] = true,
            [(typeof(PersonGroup), nameof(PersonGroup.NId))] = true,
            [(typeof(PersonGroupSegregationTag), nameof(PersonGroupSegregationTag.Name))] = true,
            [(typeof(PersonSegregationTag), nameof(PersonSegregationTag.Name))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Person), nameof(Person.PersonSegregationTags))] = ToChildren(
                nameof(PersonSegregationTag.Person_Id), nameof(PersonSegregationTag.Person_IsDeleted)),
            [(typeof(PersonGroup), nameof(PersonGroup.PersonGroupSegregationTags))] = ToChildren(
                nameof(PersonGroupSegregationTag.PersonGroup_Id), nameof(PersonGroupSegregationTag.PersonGroup_IsDeleted)),
            [(typeof(PersonGroupSegregationTag), nameof(PersonGroupSegregationTag.PersonGroup))] = ToParent(
                nameof(PersonGroupSegregationTag.PersonGroup_Id), nameof(PersonGroupSegregationTag.PersonGroup_IsDeleted)),
            [(typeof(PersonSegregationTag), nameof(PersonSegregationTag.Person))] = ToParent(
                nameof(PersonSegregationTag.Person_Id), nameof(PersonSegregationTag.Person_IsDeleted))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>> AssociationNavigations { get; } =
        new Dictionary<(Type, string), Func<Navigate>>
        {
            [(typeof(Person), nameof(Person.PersonGroups))] = PersonGroups.FromLeft,
            [(typeof(PersonGroup), nameof(PersonGroup.Persons))] = PersonGroups.FromRight
        };

    private sealed class PersonGroupLink
    {
        public Guid Person_Id { get; set; }

        public long? Person_IsDeleted { get; set; }

        public Guid PersonGroup_Id { get; set; }

        public long? PersonGroup_IsDeleted { get; set; }
    }
}
