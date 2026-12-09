namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Updates one or more properties of an Equipment Graph Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentGraphConfiguration
    : AppCommandBase<UpdateEquipmentGraphConfiguration, UpdateEquipmentGraphConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentGraphConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentGraphConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Graph Configuration that has to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration that has to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new name of the Equipment Graph Configuration that has to be updated. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The new description of the Equipment Graph Configuration that has to be updated. Maximum length:
        /// 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
