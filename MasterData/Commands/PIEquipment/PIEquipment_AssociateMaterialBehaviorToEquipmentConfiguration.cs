namespace Opcenter.Sdk.MasterData.Commands.PIEquipment;

/// <summary>
/// Associates a Material Behavior Configuration to the Equipment Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public sealed class PIEquipment_AssociateMaterialBehaviorToEquipmentConfiguration
    : AppCommandBase<PIEquipment_AssociateMaterialBehaviorToEquipmentConfiguration, PIEquipment_AssociateMaterialBehaviorToEquipmentConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIEquipment_AssociateMaterialBehaviorToEquipmentConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIEquipment_AssociateMaterialBehaviorToEquipmentConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Configuration.
        /// </param>
        /// <param name="materialBehaviorTypeNId">
        /// The natural key identifier of the Material Behavior Type. If empty no Material Behavior is
        /// assigned. Maximum length: 255
        /// </param>
        public Request(Guid id, string materialBehaviorTypeNId)
        {
            ArgumentNullException.ThrowIfNull(materialBehaviorTypeNId);

            Id = id;
            MaterialBehaviorTypeNId = materialBehaviorTypeNId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Material Behavior Type. If empty no Material Behavior is
        /// assigned. Maximum length: 255
        /// </summary>
        public string MaterialBehaviorTypeNId { get; }
    }
}
