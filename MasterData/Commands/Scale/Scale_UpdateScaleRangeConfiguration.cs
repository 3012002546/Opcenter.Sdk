namespace Opcenter.Sdk.MasterData.Commands.Scale;

/// <summary>
/// Updates the given ScaleRangeConfiguration of the given EquipmentConfiguration Entity. The command checks
/// the ScaleRangeConfiguration Entity :
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_UpdateScaleRangeConfiguration
    : AppCommandBase<Scale_UpdateScaleRangeConfiguration, Scale_UpdateScaleRangeConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_UpdateScaleRangeConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_UpdateScaleRangeConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="scaleRangeConfigurationId">
        /// The primary key identifier of the ScaleRangeConfiguration Entity.
        /// </param>
        /// <param name="minValue">
        /// The start value of the range of the ScaleRangeConfiguration Entity.
        /// </param>
        /// <param name="maxValue">
        /// The final value of the range of the ScaleRangeConfiguration Entity.
        /// </param>
        /// <param name="precision">
        /// The precision of the ScaleRangeConfiguration Entity.
        /// </param>
        /// <param name="uoMNId">
        /// The natural identifier of the UoM of the ScaleRangeConfiguration Entity. Maximum length: 255
        /// </param>
        public Request(
            Guid scaleRangeConfigurationId,
            decimal minValue,
            decimal maxValue,
            decimal precision,
            string uoMNId)
        {
            ArgumentNullException.ThrowIfNull(uoMNId);

            ScaleRangeConfigurationId = scaleRangeConfigurationId;
            MinValue = minValue;
            MaxValue = maxValue;
            Precision = precision;
            UoMNId = uoMNId;
        }

        /// <summary>
        /// The primary key identifier of the ScaleRangeConfiguration Entity.
        /// </summary>
        public Guid ScaleRangeConfigurationId { get; }

        /// <summary>
        /// The start value of the range of the ScaleRangeConfiguration Entity.
        /// </summary>
        public decimal MinValue { get; }

        /// <summary>
        /// The final value of the range of the ScaleRangeConfiguration Entity.
        /// </summary>
        public decimal MaxValue { get; }

        /// <summary>
        /// The precision of the ScaleRangeConfiguration Entity.
        /// </summary>
        public decimal Precision { get; }

        /// <summary>
        /// The natural identifier of the UoM of the ScaleRangeConfiguration Entity. Maximum length: 255
        /// </summary>
        public string UoMNId { get; }
    }
}
