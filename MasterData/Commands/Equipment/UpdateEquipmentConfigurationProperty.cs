using Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates the value of an Equipment Configuration Property. This command can also be used to add Attributes
/// to the Equipment Configuration Property.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentConfigurationProperty
    : AppCommandBase<UpdateEquipmentConfigurationProperty, UpdateEquipmentConfigurationProperty.Request, UpdateEquipmentConfigurationProperty.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentConfigurationProperty(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentConfigurationProperty.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Property to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Property to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new value of the Property. Maximum length: 512
        /// </summary>
        public string? PropertyValue { get; init; }

        /// <summary>
        /// The list of Attributes to be added to the Equipment Configuration Property.
        /// </summary>
        public List<PropertyParameterType>? Attributes { get; init; }

        /// <summary>
        /// The new value of the Property Operational flag.
        /// </summary>
        public bool? Operational { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateEquipmentConfigurationProperty.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the primary key identifiers of the Attributes that have been added to the Equipment
        /// Configuration Property.
        /// </summary>
        public List<Guid>? AttributeIds { get; init; }
    }
}
