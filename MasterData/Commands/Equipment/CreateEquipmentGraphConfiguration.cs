namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates a new Equipment Graph Configuration. The type of Equipment Graph Configuration is specified by the
/// type parameter, whose possible values are Hierarchy and Flow.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentGraphConfiguration
    : AppCommandBase<CreateEquipmentGraphConfiguration, CreateEquipmentGraphConfiguration.Request, CreateEquipmentGraphConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentGraphConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentGraphConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the new Equipment Graph Configuration. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the new Equipment Graph Configuration. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the new Equipment Graph Configuration. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the new Equipment Graph Configuration. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The Type of the new Equipment Graph Configuration. Default values are Hierarchy and Flow. Maximum
        /// length: 255
        /// </summary>
        public string? Type { get; init; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentGraphConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
