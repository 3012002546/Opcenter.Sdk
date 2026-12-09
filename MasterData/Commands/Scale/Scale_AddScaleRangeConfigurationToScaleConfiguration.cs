namespace Opcenter.Sdk.MasterData.Commands.Scale;

/// <summary>
/// Adds a ScaleRangeConfiguration to a ScaleConfigurationProperties Facet of the given EquipmentConfiguration
/// Entity. The commands checks the given EquipmentConfiguraiton:
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_AddScaleRangeConfigurationToScaleConfiguration
    : AppCommandBase<Scale_AddScaleRangeConfigurationToScaleConfiguration, Scale_AddScaleRangeConfigurationToScaleConfiguration.Request, Scale_AddScaleRangeConfigurationToScaleConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_AddScaleRangeConfigurationToScaleConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_AddScaleRangeConfigurationToScaleConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationNId">
        /// The natural identifier of the EquipmentConfiguration Entity. Maximum length: 255
        /// </param>
        /// <param name="minValue">
        /// The start value of the range of the ScaleRangeConfiguration Entity.
        /// </param>
        /// <param name="uoMNId">
        /// The natural identifier of the UoM of the ScaleRangeConfiguration Entity. Maximum length: 255
        /// </param>
        /// <param name="maxValue">
        /// The final value of the range of the ScaleRangeConfiguration Entity.
        /// </param>
        /// <param name="precision">
        /// The precision of the ScaleRangeConfiguration Entity.
        /// </param>
        public Request(
            string equipmentConfigurationNId,
            decimal minValue,
            string uoMNId,
            decimal maxValue,
            decimal precision)
        {
            ArgumentNullException.ThrowIfNull(equipmentConfigurationNId);
            ArgumentNullException.ThrowIfNull(uoMNId);

            EquipmentConfigurationNId = equipmentConfigurationNId;
            MinValue = minValue;
            UoMNId = uoMNId;
            MaxValue = maxValue;
            Precision = precision;
        }

        /// <summary>
        /// The natural identifier of the EquipmentConfiguration Entity. Maximum length: 255
        /// </summary>
        public string EquipmentConfigurationNId { get; }

        /// <summary>
        /// The start value of the range of the ScaleRangeConfiguration Entity.
        /// </summary>
        public decimal MinValue { get; }

        /// <summary>
        /// The natural identifier of the UoM of the ScaleRangeConfiguration Entity. Maximum length: 255
        /// </summary>
        public string UoMNId { get; }

        /// <summary>
        /// The final value of the range of the ScaleRangeConfiguration Entity.
        /// </summary>
        public decimal MaxValue { get; }

        /// <summary>
        /// The precision of the ScaleRangeConfiguration Entity.
        /// </summary>
        public decimal Precision { get; }
    }

    /// <summary>
    /// The result returned by Scale_AddScaleRangeConfigurationToScaleConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? ScaleRangeConfigurationId { get; init; }
    }
}
