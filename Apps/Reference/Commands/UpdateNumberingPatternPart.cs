using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates the Numbering Pattern Part.
/// </summary>
public sealed class UpdateNumberingPatternPart
    : ReferenceCommandBase<UpdateNumberingPatternPart, UpdateNumberingPatternPart.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateNumberingPatternPart(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateNumberingPatternPart.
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
        /// The primary key of the Numbering Pattern Part to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The constant string value that is an optional part of the Numbering Pattern. Maximum length is /// 255.
        /// </summary>
        public string? Constant { get; init; }

        /// <summary>
        /// The primary key identifier of the Counter associated to Numbering Pattern Part that is an
        /// optional part of the Numbering Pattern.
        /// </summary>
        public Guid? CounterId { get; init; }

        /// <summary>
        /// The natural identifier of the parameter. Maximum length is 255.
        /// </summary>
        public string? ParameterNId { get; init; }

        /// <summary>
        /// The string representing the date format defined as an optional part of the Numbering
        /// Pattern. Maximum length is 255.
        /// </summary>
        public string? Timestamp { get; init; }

        /// <summary>
        /// -Maximum length: 255.
        /// </summary>
        public string? RegularExpression { get; init; }

        /// <summary>
        /// -Maximum length: 255.
        /// </summary>
        public string? CustomPart { get; init; }
    }
}
