namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Creates a Label Tag.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class CreateLabelTag
    : AppCommandBase<CreateLabelTag, CreateLabelTag.Request, CreateLabelTag.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateLabelTag(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateLabelTag.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Label Tag. Maximum length: 255
        /// </param>
        /// <param name="type">
        /// The value type of the Label Tag. Maximum length: 255
        /// </param>
        /// <param name="labelTypeId">
        /// The primary key identifier of the Label Type parent.
        /// </param>
        /// <param name="variableName">
        /// The variable name of the Label Tag. Maximum length: 255
        /// </param>
        public Request(string nId, string type, Guid labelTypeId, string variableName)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(type);
            ArgumentNullException.ThrowIfNull(variableName);

            NId = nId;
            Type = type;
            LabelTypeId = labelTypeId;
            VariableName = variableName;
        }

        /// <summary>
        /// The natural key identifier of the Label Tag. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The value type of the Label Tag. Maximum length: 255
        /// </summary>
        public string Type { get; }

        /// <summary>
        /// The value assigned as default value for the Label Tag. Maximum length: 255
        /// </summary>
        public string? DefaultValue { get; init; }

        /// <summary>
        /// The value format of the Label Tag. Maximum length: 255
        /// </summary>
        public string? Format { get; init; }

        /// <summary>
        /// The primary key identifier of the Label Type parent.
        /// </summary>
        public Guid LabelTypeId { get; }

        /// <summary>
        /// The variable name of the Label Tag. Maximum length: 255
        /// </summary>
        public string VariableName { get; }
    }

    /// <summary>
    /// The result returned by CreateLabelTag.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Label Tag.
        /// </summary>
        public Guid? LabelTagId { get; init; }
    }
}
