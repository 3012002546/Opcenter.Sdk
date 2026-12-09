namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Updates a Label Tag.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class UpdateLabelTag
    : AppCommandBase<UpdateLabelTag, UpdateLabelTag.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateLabelTag(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateLabelTag.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Label Tag to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Label Tag to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value type of the Label Tag. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }

        /// <summary>
        /// The value assigned as default value for the Label Tag. Maximum length: 255
        /// </summary>
        public string? DefaultValue { get; init; }

        /// <summary>
        /// The value format of the Label Tag. Maximum length: 255
        /// </summary>
        public string? Format { get; init; }

        /// <summary>
        /// The variable name of the Label Tag. Maximum length: 255
        /// </summary>
        public string? VariableName { get; init; }
    }
}
