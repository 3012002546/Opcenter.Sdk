namespace Opcenter.Sdk.OperationalData.Commands.EquipmentAllocation;

/// <summary>
/// The command will:
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public sealed class EquipmentAllocation_ReleaseEquipment
    : AppCommandBase<EquipmentAllocation_ReleaseEquipment, EquipmentAllocation_ReleaseEquipment.Request, EquipmentAllocation_ReleaseEquipment.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentAllocation_ReleaseEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentAllocation_ReleaseEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentNIdToRelease">
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </param>
        public Request(string equipmentNIdToRelease)
        {
            ArgumentNullException.ThrowIfNull(equipmentNIdToRelease);

            EquipmentNIdToRelease = equipmentNIdToRelease;
        }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNIdToRelease { get; }
    }

    /// <summary>
    /// The result returned by EquipmentAllocation_ReleaseEquipment.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Equipment.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
