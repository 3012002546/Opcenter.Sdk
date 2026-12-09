namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Reading;

/// <summary>
/// The family type of the entities which can be activated.
/// </summary>
public enum ActivationFamilyType
{
    /// <summary>
    /// Automation Node Types and Automation Node Instances.
    /// </summary>
    TypesAndInstances = 1,

    /// <summary>
    /// Automation Channels.
    /// </summary>
    Channels,

    /// <summary>
    /// Reset of the configuration.
    /// </summary>
    ResetConfiguration
}
