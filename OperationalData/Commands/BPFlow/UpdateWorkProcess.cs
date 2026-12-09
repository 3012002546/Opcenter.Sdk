namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Updates an existing Work Process.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class UpdateWorkProcess
    : AppCommandBase<UpdateWorkProcess, UpdateWorkProcess.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Process to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Process to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Work Process. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Process. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
