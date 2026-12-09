namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Deletes an existing Hazard And Safety Pictogram.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class DeleteHazardAndSafetyPictogram
    : AppCommandBase<DeleteHazardAndSafetyPictogram, DeleteHazardAndSafetyPictogram.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteHazardAndSafetyPictogram(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteHazardAndSafetyPictogram.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Hazard And Safety Pictogram to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Pictogram to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
