namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Creates a Label Template.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class CreateLabelTemplate
    : AppCommandBase<CreateLabelTemplate, CreateLabelTemplate.Request, CreateLabelTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateLabelTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateLabelTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Label Template. Maximum length: 255
        /// </param>
        /// <param name="encoding">
        /// The encoding to be used for the Label Template.
        /// </param>
        /// <param name="startDelimiter">
        /// Character which will be considered as a start delimiter for the Label Template's properties.
        /// Maximum length: 1
        /// </param>
        /// <param name="endDelimiter">
        /// Character which will be considered as an end delimiter for the Label Template's properties.
        /// Maximum length: 1
        /// </param>
        /// <param name="labelTypeId">
        /// The primary key identifier of the Label Type parent.
        /// </param>
        /// <param name="fileContent">
        /// The content of the file assigned to the Label Template. Maximum length: 1048576
        /// </param>
        /// <param name="fileType">
        /// The type of the file assigned to the Label Template. Maximum length: 255
        /// </param>
        /// <param name="fileName">
        /// The name of the file assigned to the Label Template. Maximum length: 255
        /// </param>
        /// <param name="formattingCulture">
        /// The formatting culture of the Label Template. Maximum length: 255
        /// </param>
        public Request(
            string nId,
            Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts.Encoding encoding,
            string startDelimiter,
            string endDelimiter,
            Guid labelTypeId,
            byte[] fileContent,
            string fileType,
            string fileName,
            string formattingCulture)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(startDelimiter);
            ArgumentNullException.ThrowIfNull(endDelimiter);
            ArgumentNullException.ThrowIfNull(fileContent);
            ArgumentNullException.ThrowIfNull(fileType);
            ArgumentNullException.ThrowIfNull(fileName);
            ArgumentNullException.ThrowIfNull(formattingCulture);

            NId = nId;
            Encoding = encoding;
            StartDelimiter = startDelimiter;
            EndDelimiter = endDelimiter;
            LabelTypeId = labelTypeId;
            FileContent = fileContent;
            FileType = fileType;
            FileName = fileName;
            FormattingCulture = formattingCulture;
        }

        /// <summary>
        /// The natural key identifier of the Label Template. Maximum length: 255
        /// </summary>
        public string NId { get; }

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
        public global::Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts.Encoding Encoding { get; }

        /// <summary>
        /// Character which will be considered as a start delimiter for the Label Template's properties.
        /// Maximum length: 1
        /// </summary>
        public string StartDelimiter { get; }

        /// <summary>
        /// Character which will be considered as an end delimiter for the Label Template's properties.
        /// Maximum length: 1
        /// </summary>
        public string EndDelimiter { get; }

        /// <summary>
        /// The primary key identifier of the Label Type parent.
        /// </summary>
        public Guid LabelTypeId { get; }

        /// <summary>
        /// The content of the file assigned to the Label Template. Maximum length: 1048576
        /// </summary>
        public byte[] FileContent { get; }

        /// <summary>
        /// The type of the file assigned to the Label Template. Maximum length: 255
        /// </summary>
        public string FileType { get; }

        /// <summary>
        /// The name of the file assigned to the Label Template. Maximum length: 255
        /// </summary>
        public string FileName { get; }

        /// <summary>
        /// The formatting culture of the Label Template. Maximum length: 255
        /// </summary>
        public string FormattingCulture { get; }
    }

    /// <summary>
    /// The result returned by CreateLabelTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Label Template.
        /// </summary>
        public Guid? LabelTemplateId { get; init; }
    }
}
