namespace Opcenter.Sdk.OperationalData.Commands.Scale;

/// <summary>
/// Indicates that a continuous reading of the weight (applied on the scale) is requested to the Equipment by
/// firing a StartContinuousWeighingRequested event.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_StartContinuousWeighing
    : AppCommandBase<Scale_StartContinuousWeighing, Scale_StartContinuousWeighing.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_StartContinuousWeighing(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_StartContinuousWeighing.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentNId">
        /// The natural identifier of the related Equipment. Maximum length: 255
        /// </param>
        public Request(string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The natural identifier of the related Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }
    }
}
