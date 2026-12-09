namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Updates the value of a visual detected failure.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateVisualDetectedFailurewithES
    : AppCommandBase<UpdateVisualDetectedFailurewithES, UpdateVisualDetectedFailurewithES.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateVisualDetectedFailurewithES(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateVisualDetectedFailurewithES.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The Opcenter Id input field.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The Opcenter Id input field.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Opcenter Count input field.
        /// </summary>
        public int? Count { get; init; }

        /// <summary>
        /// The Opcenter Coords input field. Maximum length: 4096.
        /// </summary>
        public string? Coords { get; init; }
    }
}
