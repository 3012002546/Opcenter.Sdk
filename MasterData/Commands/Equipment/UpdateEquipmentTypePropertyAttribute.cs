using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates the type and/or the value of an Equipment Type Property Attribute.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentTypePropertyAttribute
    : AppCommandBase<UpdateEquipmentTypePropertyAttribute, UpdateEquipmentTypePropertyAttribute.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentTypePropertyAttribute(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentTypePropertyAttribute.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Type Property Attribute.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Type Property Attribute.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new type of the Equipment Type Property Attribute.
        /// </summary>
        public SupportedTypes? AttributeType { get; init; }

        /// <summary>
        /// The new value of the Equipment Type Property Attribute. Maximum length: 255
        /// </summary>
        public string? AttributeValue { get; init; }

        /// <summary>
        /// The new value of the Attribute Operational flag.
        /// </summary>
        public bool? Operational { get; init; }
    }
}
