using Opcenter.Sdk.MasterData.Entitys.Types.Scale_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Scale;

/// <summary>
/// Updates the ScaleConfigurationProperties�Facet of the given EquipmentConfiguration. Calls the
/// UpdateEquipmentConfiguration�command. If successful, it updates the related
/// ScaleConfigurationProperties�Facet. If the UpdateEquipmentConfiguration command fails, the command
/// UpdateScaleConfiguration throws the error 11800 containing the error message thrown by
/// UpdateEquipmentConfiguration.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_UpdateScaleConfiguration
    : AppCommandBase<Scale_UpdateScaleConfiguration, Scale_UpdateScaleConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_UpdateScaleConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_UpdateScaleConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the EquipmentConfiguration Entity to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the EquipmentConfiguration Entity to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the EquipmentConfiguration Entity. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information about the EquipmentConfiguration Entity. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the EquipmentConfiguration Level associated to the
        /// EquipmentConfiguration Entity. Maximum length: 255
        /// </summary>
        public string? LevelNId { get; init; }

        /// <summary>
        /// The name of the Opcenter Connect Adapter to be used to communicate with the physical scale.
        /// Maximum length: 255
        /// </summary>
        public string? ConnectAdapterName { get; init; }

        /// <summary>
        /// The Opcenter Channel Source associated to the Opcenter Connect Adapter used to communicate with
        /// the physical scale. Maximum length: 255
        /// </summary>
        public string? ConnectChannelSource { get; init; }

        /// <summary>
        /// The port of the Opcenter Connect Channel Source to be used to communicate with the physical scale.
        /// Maximum length: 255
        /// </summary>
        public string? ConnectChannelSourcePort { get; init; }

        /// <summary>
        /// The type of the scale. Possible values: OPCScale, SerialScale
        /// </summary>
        public ScaleTypes? ScaleType { get; init; }
    }
}
