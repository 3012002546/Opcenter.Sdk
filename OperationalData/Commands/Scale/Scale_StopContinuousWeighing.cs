namespace Opcenter.Sdk.OperationalData.Commands.Scale;

/// <summary>
/// Indicates that the continuous reading of the weight (applied on the scale) has to be canceled by firing a
/// StopContinuousWeighingRequested event.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_StopContinuousWeighing
    : AppCommandBase<Scale_StopContinuousWeighing, Scale_StopContinuousWeighing.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_StopContinuousWeighing(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_StopContinuousWeighing.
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
