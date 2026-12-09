using Opcenter.Sdk.MasterData.Entitys.Types.Scale_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Scale;

/// <summary>
/// Calls the CreateEquipmentConfiguration�command. If successful, it adds the
/// ScaleConfigurationProperties�facet to the newly-created EquipmentConfiguration. If the
/// CreateEquipmentConfiguration command fails, the error 11325 is returned, containing the error message
/// thrown by CreateEquipmentConfiguration.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_CreateScaleConfiguration
    : AppCommandBase<Scale_CreateScaleConfiguration, Scale_CreateScaleConfiguration.Request, Scale_CreateScaleConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_CreateScaleConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_CreateScaleConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Equipment Configuration. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Equipment Type used as template. Maximum length: 255
        /// </summary>
        public string? EquipmentTypeNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Equipment Configuration. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Configuration. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration Level associated to the Equipment
        /// Configuration. Maximum length: 255
        /// </summary>
        public string? LevelNId { get; init; }

        /// <summary>
        /// The list of natural key identifier of the State Machines.
        /// </summary>
        public List<string>? StateMachineNIds { get; init; }

        /// <summary>
        /// The type of the scale. Possible values: OPCScale, SerialScale
        /// </summary>
        public ScaleTypes? ScaleType { get; init; }
    }

    /// <summary>
    /// The result returned by Scale_CreateScaleConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Equipment Configuration.
        /// </summary>
        public Guid? EquipmentConfigurationId { get; init; }
    }
}
