namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates one or more properties of an Equipment Group Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentGroupConfiguration
    : AppCommandBase<UpdateEquipmentGroupConfiguration, UpdateEquipmentGroupConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentGroupConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentGroupConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Group Configuration that must be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Group Configuration that must be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Equipment Group Configuration. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional Information on the Equipment Group Configuration. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// A label that further classifies the Equipment Group Configuration either from a logical or a
        /// functional point of view. Maximum length: 255
        /// </summary>
        public string? Category { get; init; }
    }
}
