using Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates an Equipment Configuration using an Equipment Type as template.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentConfiguration
    : AppCommandBase<CreateEquipmentConfiguration, CreateEquipmentConfiguration.Request, CreateEquipmentConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentConfiguration.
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
        /// The name assigned to the Equipment Configuration. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Configuration. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The list of natural key identifier of the State Machines.
        /// </summary>
        public List<string>? EquipmentConfigStateMachineNids { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration Level associated to the Equipment
        /// Configuration. Maximum length: 255
        /// </summary>
        public string? LevelNId { get; init; }

        /// <summary>
        /// List of Properties to be added to the Equipment Configuration.
        /// </summary>
        public List<PropertyWithAttributesParameterType>? Properties { get; init; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Equipment Configuration.
        /// </summary>
        public Guid? EquipmentConfigurationId { get; init; }
    }
}
