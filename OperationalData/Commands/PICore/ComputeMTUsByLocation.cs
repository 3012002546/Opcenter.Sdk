using Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Lists the MTUs that have passed through the equipment/location and relative stop-time information.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class ComputeMTUsByLocation
    : AppCommandBase<ComputeMTUsByLocation, ComputeMTUsByLocation.Request, ComputeMTUsByLocation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ComputeMTUsByLocation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ComputeMTUsByLocation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentNId">
        /// The natural identifier of the equipment. The equipment and the location are mutually exclusive.
        /// Maximum length: 255
        /// </param>
        /// <param name="fromTime">
        /// Time (in UTC) defining the lower limit of the search.
        /// </param>
        /// <param name="toTime">
        /// Time (in UTC) defining the upper limit of the search.
        /// </param>
        public Request(string equipmentNId, DateTimeOffset fromTime, DateTimeOffset toTime)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            EquipmentNId = equipmentNId;
            FromTime = fromTime;
            ToTime = toTime;
        }

        /// <summary>
        /// The natural identifier of the equipment. The equipment and the location are mutually exclusive.
        /// Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }

        /// <summary>
        /// Time (in UTC) defining the lower limit of the search.
        /// </summary>
        public DateTimeOffset FromTime { get; }

        /// <summary>
        /// Time (in UTC) defining the upper limit of the search.
        /// </summary>
        public DateTimeOffset ToTime { get; }
    }

    /// <summary>
    /// The result returned by ComputeMTUsByLocation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of MTUs.
        /// </summary>
        public List<MTUByLocation>? MTUsByLocation { get; init; }
    }
}
