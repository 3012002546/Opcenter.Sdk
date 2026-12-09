namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Updates an existing Failure.
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class UpdateFailure
    : AppCommandBase<UpdateFailure, UpdateFailure.Request, UpdateFailure.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Failure to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// DEPRECATED - List of the primary key identifiers of the Attachments to associate to the Failure
        /// </summary>
        public List<string>? Attachments { get; init; }

        /// <summary>
        /// The name assigned to the Failure Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Failure Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The primary key identifier of the Failure to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// List of the primary key identifiers of the Actions to associate to the Failure
        /// </summary>
        public List<Guid>? ActionAssociations { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateFailure.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the Actions associated to the Failure
        /// </summary>
        public List<Guid>? ActionAssociationsIds { get; init; }
    }
}
