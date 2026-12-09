namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates a new Equipment Graph Type.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentGraphType
    : AppCommandBase<CreateEquipmentGraphType, CreateEquipmentGraphType.Request, CreateEquipmentGraphType.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentGraphType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentGraphType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Equipment Graph Type. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural identifier of the Equipment Graph Type. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the Equipment Graph Type. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Graph Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentGraphType.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Equipment Graph Type that has been created.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
