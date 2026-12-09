namespace Opcenter.Sdk.MasterData.Entitys.ATN_MS;

/// <summary>
/// FOR INTERNAL USE ONLY. Represents the current logical version of the Automation Gateway data.
/// </summary>
public class VersionHistory : Entity
{
    /// <summary>
    /// The logical version of the Automation Gateway data. Part of the logical key in the Opcenter model.
    /// </summary>
    public int Version { get; set; }

    /// <summary>
    /// True if the Migration procedure has been performed, false otherwise.
    /// </summary>
    public bool? MigrationDone { get; set; }

    /// <summary>
    /// True if the Activation to the Automation Gateway Server has been performed after the Migration
    /// procedure, false otherwise.
    /// </summary>
    public bool? ActivationDone { get; set; }
}
