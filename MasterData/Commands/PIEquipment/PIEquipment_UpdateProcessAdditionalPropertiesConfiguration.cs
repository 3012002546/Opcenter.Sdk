namespace Opcenter.Sdk.MasterData.Commands.PIEquipment;

/// <summary>
/// Updates extended process properties for the given Equipment Configuration. If none exists, it creates
/// empty ones. The command performs the following checks:
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public sealed class PIEquipment_UpdateProcessAdditionalPropertiesConfiguration
    : AppCommandBase<PIEquipment_UpdateProcessAdditionalPropertiesConfiguration, PIEquipment_UpdateProcessAdditionalPropertiesConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIEquipment_UpdateProcessAdditionalPropertiesConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIEquipment_UpdateProcessAdditionalPropertiesConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Equipment Configuration.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The minimum quantity that can be stored in the equipment.
        /// </summary>
        public decimal? MinQuantity { get; init; }

        /// <summary>
        /// The maximum quantity that can be stored in the equipment.
        /// </summary>
        public decimal? MaxQuantity { get; init; }

        /// <summary>
        /// The minimum level that can be stored in the equipment.
        /// </summary>
        public decimal? MinLevel { get; init; }

        /// <summary>
        /// The maximum level that can be stored in the equipment.
        /// </summary>
        public decimal? MaxLevel { get; init; }

        /// <summary>
        /// The unit of measure used to define the capacity of the piece of equipment. Maximum length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// A flag that indicates if the piece of equipment should only handle a material issued from a single
        /// lot.
        /// </summary>
        public bool? IsSingleLot { get; init; }

        /// <summary>
        /// A flag that indicates if the piece of equipment should only handle one kind of material.
        /// </summary>
        public bool? IsSingleMaterial { get; init; }

        /// <summary>
        /// The Material Group allowed to be used with the piece of equipment. Maximum length: 255
        /// </summary>
        public string? AllowedMaterialGroupNId { get; init; }

        /// <summary>
        /// The Material allowed to be used with the piece of equipment. Maximum length: 255
        /// </summary>
        public string? AllowedMaterialNId { get; init; }

        /// <summary>
        /// The identifier of the Equipment Configuration.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The identifier of the state machine on which the system will rely on, in order to manage the main
        /// state of the piece of equipment (respective to this Equipment Configuration). Maximum length: 255
        /// </summary>
        public string? MainStateMachineNId { get; init; }
    }
}
