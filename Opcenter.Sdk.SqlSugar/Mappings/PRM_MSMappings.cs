using Opcenter.Sdk.Librarys.PRM_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PRM_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Person)] = "dbo.Person_Siemens_Sima_950534528",
        [typeof(PersonGroup)] = "dbo.PersonGroup_Siemens_852389223",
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
}
