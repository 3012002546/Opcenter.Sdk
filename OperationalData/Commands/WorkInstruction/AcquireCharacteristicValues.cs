using Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// It will get the Characteristics values from the 3rd party
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AcquireCharacteristicValues
    : AppCommandBase<AcquireCharacteristicValues, AcquireCharacteristicValues.Request, AcquireCharacteristicValues.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AcquireCharacteristicValues(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AcquireCharacteristicValues.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="characteristicRepresentationItemId">
        /// The identifier of the Characteristic Representation Item.
        /// </param>
        public Request(Guid characteristicRepresentationItemId)
        {
            CharacteristicRepresentationItemId = characteristicRepresentationItemId;
        }

        /// <summary>
        /// The identifier of the Characteristic Representation Item.
        /// </summary>
        public Guid CharacteristicRepresentationItemId { get; }

        /// <summary>
        /// The natural identifier of the Equipment if any. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material if any. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material if any. Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }
    }

    /// <summary>
    /// The result returned by AcquireCharacteristicValues.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the Characteristic Representation Items.
        /// </summary>
        public List<AcquisitionValueType>? CharacteristicRepresentationItems { get; init; }
    }
}
