namespace Opcenter.Sdk.OperationalData.Commands.Scale;

/// <summary>
/// Fires a ScaleValueUpdated event, containing the ScaleValue input parameter of the command.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_UpdateScaleValue
    : AppCommandBase<Scale_UpdateScaleValue, Scale_UpdateScaleValue.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_UpdateScaleValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_UpdateScaleValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="scaleValue">
        /// The value weighed by a scale.
        /// </param>
        /// <param name="scaleNodeInstanceNId">
        /// The Id of the Automation Node Instance representing the scale. Maximum length: 255
        /// </param>
        public Request(decimal scaleValue, string scaleNodeInstanceNId)
        {
            ArgumentNullException.ThrowIfNull(scaleNodeInstanceNId);

            ScaleValue = scaleValue;
            ScaleNodeInstanceNId = scaleNodeInstanceNId;
        }

        /// <summary>
        /// The value weighed by a scale.
        /// </summary>
        public decimal ScaleValue { get; }

        /// <summary>
        /// The Id of the Automation Node Instance representing the scale. Maximum length: 255
        /// </summary>
        public string ScaleNodeInstanceNId { get; }
    }
}
