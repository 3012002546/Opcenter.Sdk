namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates an Equipment Group Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentGroupConfiguration
    : AppCommandBase<CreateEquipmentGroupConfiguration, CreateEquipmentGroupConfiguration.Request, CreateEquipmentGroupConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentGroupConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentGroupConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Equipment Group Configuration. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Equipment Group Configuration. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the Equipment Group Configuration. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Group Configuration. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// A label that further classifies the Equipment Group Configuration either from a logical or a
        /// functional point of view. Maximum length: 255
        /// </summary>
        public string? Category { get; init; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentGroupConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Equipment Group Configuration that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
