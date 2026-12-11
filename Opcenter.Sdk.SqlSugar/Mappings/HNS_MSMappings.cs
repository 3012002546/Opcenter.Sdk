using Opcenter.Sdk.Librarys.HNS_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class HNS_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ConfigurationEntityLink)] = "dbo.ConfigurationEntit_1996524913",
        [typeof(HazardAndSafetyConfiguration)] = "dbo.HazardAndSafetyConf_445266666",
        [typeof(HazardAndSafetyPictogram)] = "dbo.HazardAndSafetyPic_2013230192",
        [typeof(HazardAndSafetyPictogramsOfConfiguration)] = "dbo.HazardAndSafetyPict_620956335",
        [typeof(HazardAndSafetyStatement)] = "dbo.HazardAndSafetyStat_453369276",
        [typeof(HazardAndSafetyStatementsOfConfiguration)] = "dbo.HazardAndSafetyStat_135116255"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ConfigurationEntityLink), nameof(ConfigurationEntityLink.ConfigurationNId))] = true,
            [(typeof(ConfigurationEntityLink), nameof(ConfigurationEntityLink.ConfigurationRevision))] = true,
            [(typeof(ConfigurationEntityLink), nameof(ConfigurationEntityLink.LinkedEntityId))] = true,
            [(typeof(HazardAndSafetyConfiguration), nameof(HazardAndSafetyConfiguration.IsCurrent))] = true,
            [(typeof(HazardAndSafetyConfiguration), nameof(HazardAndSafetyConfiguration.NId))] = true,
            [(typeof(HazardAndSafetyPictogram), nameof(HazardAndSafetyPictogram.NId))] = true,
            [(typeof(HazardAndSafetyPictogram), nameof(HazardAndSafetyPictogram.Type))] = true,
            [(typeof(HazardAndSafetyStatement), nameof(HazardAndSafetyStatement.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(HazardAndSafetyConfiguration), nameof(HazardAndSafetyConfiguration.StatementsOfConfiguration))] = ToChildren(
                nameof(HazardAndSafetyStatementsOfConfiguration.Configuration_Id),
                nameof(HazardAndSafetyStatementsOfConfiguration.Configuration_IsDeleted)),
            [(typeof(HazardAndSafetyConfiguration), nameof(HazardAndSafetyConfiguration.PictogramsOfConfiguration))] = ToChildren(
                nameof(HazardAndSafetyPictogramsOfConfiguration.Configuration_Id),
                nameof(HazardAndSafetyPictogramsOfConfiguration.Configuration_IsDeleted)),
            [(typeof(HazardAndSafetyPictogram), nameof(HazardAndSafetyPictogram.PictogramsOfConfiguration))] = ToChildren(
                nameof(HazardAndSafetyPictogramsOfConfiguration.Pictogram_Id),
                nameof(HazardAndSafetyPictogramsOfConfiguration.Pictogram_IsDeleted)),
            [(typeof(HazardAndSafetyStatement), nameof(HazardAndSafetyStatement.StatementsOfConfiguration))] = ToChildren(
                nameof(HazardAndSafetyStatementsOfConfiguration.Statement_Id),
                nameof(HazardAndSafetyStatementsOfConfiguration.Statement_IsDeleted)),
            [(typeof(HazardAndSafetyPictogramsOfConfiguration), nameof(HazardAndSafetyPictogramsOfConfiguration.Configuration))] = ToParent(
                nameof(HazardAndSafetyPictogramsOfConfiguration.Configuration_Id), nameof(HazardAndSafetyPictogramsOfConfiguration.Configuration_IsDeleted)),
            [(typeof(HazardAndSafetyPictogramsOfConfiguration), nameof(HazardAndSafetyPictogramsOfConfiguration.Pictogram))] = ToParent(
                nameof(HazardAndSafetyPictogramsOfConfiguration.Pictogram_Id), nameof(HazardAndSafetyPictogramsOfConfiguration.Pictogram_IsDeleted)),
            [(typeof(HazardAndSafetyStatementsOfConfiguration), nameof(HazardAndSafetyStatementsOfConfiguration.Configuration))] = ToParent(
                nameof(HazardAndSafetyStatementsOfConfiguration.Configuration_Id), nameof(HazardAndSafetyStatementsOfConfiguration.Configuration_IsDeleted)),
            [(typeof(HazardAndSafetyStatementsOfConfiguration), nameof(HazardAndSafetyStatementsOfConfiguration.Statement))] = ToParent(
                nameof(HazardAndSafetyStatementsOfConfiguration.Statement_Id), nameof(HazardAndSafetyStatementsOfConfiguration.Statement_IsDeleted))
        };
}
