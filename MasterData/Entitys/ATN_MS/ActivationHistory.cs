using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.ATN_MS;

/// <summary>
/// Defines the behaviour of the activation process
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public class ActivationHistory : Entity<ActivationHistory>
{
    /// <summary>
    /// The time stamp when the Activation is finished, or null if an error occurs.
    /// </summary>
    public DateTimeOffset? EndActivation { get; set; }

    /// <summary>
    /// The family type of the Activation. The options are: Automation Channels, Automation Node Types and
    /// Instance or Reset of the configuration.
    /// </summary>
    public ActivationFamilyType? ActivationFamilyType { get; set; }

    /// <summary>
    /// The Activation has finished. Default: false
    /// </summary>
    public bool? ActivationIsFinished { get; set; }

    /// <summary>
    /// The time stamp when the Activation is requested.
    /// </summary>
    public DateTimeOffset TimeStamp { get; set; }

    /// <summary>
    /// True if the Activation implies a full activation.
    /// </summary>
    public bool IsFullActivation { get; set; }

    /// <summary>
    /// The time stamp when the Activation has expired and it will be possible to execute another one.
    /// </summary>
    public DateTimeOffset Expiration { get; set; }

    /// <summary>
    /// The number of items that will be activated.
    /// </summary>
    public int ItemsCount { get; set; }
}
