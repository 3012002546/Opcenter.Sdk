namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Updates a Label Type.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class UpdateLabelType
    : AppCommandBase<UpdateLabelType, UpdateLabelType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateLabelType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateLabelType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Label Type to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Label Type to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Additional information on the Label Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The name assigned to the Label Type. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }
    }
}
