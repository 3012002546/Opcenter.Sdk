namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Deletes the selected Equipment Graph Configurations.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentGraphConfigurations
    : AppCommandBase<DeleteEquipmentGraphConfigurations, DeleteEquipmentGraphConfigurations.Request, DeleteEquipmentGraphConfigurations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentGraphConfigurations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentGraphConfigurations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The Opcenter Ids input field.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteEquipmentGraphConfigurations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedEquipmentGraphConfigurations output field.
        /// </summary>
        public List<Guid>? DeletedEquipmentGraphConfigurations { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedEquipmentGraphConfigurations output field.
        /// </summary>
        public List<Guid>? NotDeletedEquipmentGraphConfigurations { get; init; }
    }
}
