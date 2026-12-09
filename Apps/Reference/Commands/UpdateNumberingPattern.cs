using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Apps.Reference.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates the Numbering Pattern.
/// </summary>
public sealed class UpdateNumberingPattern
    : ReferenceCommandBase<UpdateNumberingPattern, UpdateNumberingPattern.Request, UpdateNumberingPattern.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateNumberingPattern(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateNumberingPattern.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="id">
        /// The Opcenter Id value.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Numbering Pattern to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The name assigned to the Numbering Pattern. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Numbering Pattern. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The list of the Numbering Pattern Parts making up the Numbering Pattern.
        /// </summary>
        public List<NumberingPatternPartsParameterType>? NumberingPatternParts { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command UpdateNumberingPattern.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -.
        /// </summary>
        public Guid? NumberingPatternPartId { get; init; }
    }
}
