namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Updates a Label Template.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class UpdateLabelTemplate
    : AppCommandBase<UpdateLabelTemplate, UpdateLabelTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateLabelTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateLabelTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Label Template to be updated.
        /// </param>
        /// <param name="formattingCulture">
        /// The formatting culture of the Label Template. Maximum length: 255
        /// </param>
        public Request(Guid id, string formattingCulture)
        {
            ArgumentNullException.ThrowIfNull(formattingCulture);

            Id = id;
            FormattingCulture = formattingCulture;
        }

        /// <summary>
        /// The primary key identifier of the Label Template to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Additional information on the Label Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The name assigned to the Label Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The encoding to be used for the Label Template.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts.Encoding? Encoding { get; init; }

        /// <summary>
        /// Character which will be considered as a start delimiter for the Label Template's properties.
        /// Maximum length: 1
        /// </summary>
        public string? StartDelimiter { get; init; }

        /// <summary>
        /// Character which will be considered as an end delimiter for the Label Template's properties.
        /// Maximum length: 1
        /// </summary>
        public string? EndDelimiter { get; init; }

        /// <summary>
        /// The name of the file assigned to the Label Template. Maximum length: 255
        /// </summary>
        public string? FileName { get; init; }

        /// <summary>
        /// The content of the file assigned to the Label Template. Maximum length: 1048576
        /// </summary>
        public byte[]? FileContent { get; init; }

        /// <summary>
        /// The type of the file assigned to the Label Template. Maximum length: 255
        /// </summary>
        public string? FileType { get; init; }

        /// <summary>
        /// The formatting culture of the Label Template. Maximum length: 255
        /// </summary>
        public string FormattingCulture { get; }
    }
}
