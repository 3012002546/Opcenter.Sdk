namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates one or more properties of an Equipment Graph Type.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentGraphType
    : AppCommandBase<UpdateEquipmentGraphType, UpdateEquipmentGraphType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentGraphType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentGraphType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Graph Type to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Type to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new name of the Equipment Graph Type. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The new description of the Equipment Graph Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
