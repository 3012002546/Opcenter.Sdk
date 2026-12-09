namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Deletes the Equipment Graph Node Configuration. The command execution succeeds only if the Equipment Graph
/// Node Configuration you are deleting is not linked to other Equipment Graph Node Configurations.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentGraphNodeConfiguration
    : AppCommandBase<DeleteEquipmentGraphNodeConfiguration, DeleteEquipmentGraphNodeConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentGraphNodeConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentGraphNodeConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Graph Node Configuration that has to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Node Configuration that has to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
