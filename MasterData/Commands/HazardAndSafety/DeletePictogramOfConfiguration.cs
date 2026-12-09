namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Deletes an existing Pictogram of Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class DeletePictogramOfConfiguration
    : AppCommandBase<DeletePictogramOfConfiguration, DeletePictogramOfConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeletePictogramOfConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeletePictogramOfConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of a Pictogram of Configuration.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of a Pictogram of Configuration.
        /// </summary>
        public Guid Id { get; }
    }
}
