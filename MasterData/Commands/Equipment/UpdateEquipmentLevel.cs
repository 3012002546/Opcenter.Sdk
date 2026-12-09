namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// To update one or more properties of an Equipment Level.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentLevel
    : AppCommandBase<UpdateEquipmentLevel, UpdateEquipmentLevel.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentLevel(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentLevel.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Configuration Level.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration Level.
        /// </summary>
        public Guid Id { get; }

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
        public int? Level { get; init; }
    }
}
