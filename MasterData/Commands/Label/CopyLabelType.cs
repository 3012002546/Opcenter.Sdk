namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Creates a copy of an existing instance of Label Type, including its associated Label Tags and Label
/// Templates.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class CopyLabelType
    : AppCommandBase<CopyLabelType, CopyLabelType.Request, CopyLabelType.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyLabelType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyLabelType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Label Type. Maximum length: 255
        /// </param>
        /// <param name="labelTypeIdToCopy">
        /// The primary key identifier of the Label Type to copy.
        /// </param>
        public Request(string nId, Guid labelTypeIdToCopy)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
            LabelTypeIdToCopy = labelTypeIdToCopy;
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

        /// <summary>
        /// The primary key identifier of the Label Type to copy.
        /// </summary>
        public Guid LabelTypeIdToCopy { get; }
    }

    /// <summary>
    /// The result returned by CopyLabelType.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Label Type copy.
        /// </summary>
        public Guid? LabelTypeId { get; init; }
    }
}
