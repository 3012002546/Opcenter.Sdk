using Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;
using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates the type and/or the value of an Equipment Type Property. This command can also be used to add
/// Attributes to the Equipment Type Property.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentTypeProperty
    : AppCommandBase<UpdateEquipmentTypeProperty, UpdateEquipmentTypeProperty.Request, UpdateEquipmentTypeProperty.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentTypeProperty(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentTypeProperty.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Type Property to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Type Property to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The type of the Property.
        /// </summary>
        public SupportedTypes? PropertyType { get; init; }

        /// <summary>
        /// The value of the Property. Maximum length: 512
        /// </summary>
        public string? PropertyValue { get; init; }

        /// <summary>
        /// The list of Attributes that can be added to the Property.
        /// </summary>
        public List<PropertyParameterType>? Attributes { get; init; }

        /// <summary>
        /// The new value of the Property Operational flag.
        /// </summary>
        public bool? Operational { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateEquipmentTypeProperty.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of primary key identifiers of the Attributes that have been added.
        /// </summary>
        public List<Guid>? AttributeIds { get; init; }
    }
}
