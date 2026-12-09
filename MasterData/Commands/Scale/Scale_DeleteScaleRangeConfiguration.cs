namespace Opcenter.Sdk.MasterData.Commands.Scale;

/// <summary>
/// Deletes the given ScaleRangeConfiguration Entity. The commands checks if the ScaleRangeConfiguration
/// Entity exists, if not error 11807 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_DeleteScaleRangeConfiguration
    : AppCommandBase<Scale_DeleteScaleRangeConfiguration, Scale_DeleteScaleRangeConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_DeleteScaleRangeConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_DeleteScaleRangeConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="scaleRangeConfigurationId">
        /// The primary key identifier of the ScaleRangeConfiguration Entity.
        /// </param>
        public Request(Guid scaleRangeConfigurationId)
        {
            ScaleRangeConfigurationId = scaleRangeConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the ScaleRangeConfiguration Entity.
        /// </summary>
        public Guid ScaleRangeConfigurationId { get; }
    }
}
