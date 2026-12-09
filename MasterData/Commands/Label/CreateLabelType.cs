namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Creates a Label Type.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class CreateLabelType
    : AppCommandBase<CreateLabelType, CreateLabelType.Request, CreateLabelType.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateLabelType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateLabelType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Label Type. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Label Type. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Additional information on the Label Type. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The name assigned to the Label Type. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }
    }

    /// <summary>
    /// The result returned by CreateLabelType.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Label Type.
        /// </summary>
        public Guid? LabelTypeId { get; init; }
    }
}
