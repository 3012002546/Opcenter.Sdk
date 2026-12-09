namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Updates the value of a visual detected failure.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateVisualDetectedFailure
    : AppCommandBase<UpdateVisualDetectedFailure, UpdateVisualDetectedFailure.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateVisualDetectedFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateVisualDetectedFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the visual detected failure to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the visual detected failure to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Number of measured failures.
        /// </summary>
        public int? Count { get; init; }

        /// <summary>
        /// The coordinates where the detected failures have been found. Maximum length: 4096
        /// </summary>
        public string? Coords { get; init; }
    }
}
