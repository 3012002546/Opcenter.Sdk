namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Deletes an Equipment Graph Link Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class DeleteEquipmentGraphLinkConfiguration
    : AppCommandBase<DeleteEquipmentGraphLinkConfiguration, DeleteEquipmentGraphLinkConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteEquipmentGraphLinkConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteEquipmentGraphLinkConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Equipment Graph Link Configuration that has to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Link Configuration that has to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
