namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates the Attribute Value of an Equipment Configuration Property Attribute.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentConfigurationPropertyAttribute
    : AppCommandBase<UpdateEquipmentConfigurationPropertyAttribute, UpdateEquipmentConfigurationPropertyAttribute.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentConfigurationPropertyAttribute(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentConfigurationPropertyAttribute.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Configuration Property Attribute.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration Property Attribute.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new value of the Attribute. Maximum length: 255
        /// </summary>
        public string? AttributeValue { get; init; }

        /// <summary>
        /// The new value of the Attribute Operational flag.
        /// </summary>
        public bool? Operational { get; init; }
    }
}
