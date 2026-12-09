namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Creates an Equipment Configuration Level.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class CreateEquipmentLevel
    : AppCommandBase<CreateEquipmentLevel, CreateEquipmentLevel.Request, CreateEquipmentLevel.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateEquipmentLevel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateEquipmentLevel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Equipment Configuration Level. Maximum length: 255
        /// </param>
        /// <param name="level">
        /// The categorization value to be assigned to Equipment Configuration Level.
        /// </param>
        public Request(string nId, int level)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
            Level = level;
        }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration Level. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Equipment Configuration Level. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description assigned to the Equipment Configuration Level. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The categorization value to be assigned to Equipment Configuration Level.
        /// </summary>
        public int Level { get; }
    }

    /// <summary>
    /// The result returned by CreateEquipmentLevel.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? EquipConfLevelId { get; init; }
    }
}
