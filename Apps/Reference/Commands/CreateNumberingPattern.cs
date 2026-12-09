using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Apps.Reference.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a Numbering Pattern.
/// </summary>
public sealed class CreateNumberingPattern
    : ReferenceCommandBase<CreateNumberingPattern, CreateNumberingPattern.Request, CreateNumberingPattern.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateNumberingPattern(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateNumberingPattern.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="entityTypeNId">
        /// The Opcenter EntityTypeNId value.
        /// </param>
        /// <param name="nId">
        /// The Opcenter NId value.
        /// </param>
        /// <param name="numberingPatternParts">
        /// The Opcenter NumberingPatternParts value.
        /// </param>
        public Request(
            string entityTypeNId,
            string nId,
            List<NumberingPatternPartsParameterType> numberingPatternParts)
        {
            ArgumentNullException.ThrowIfNull(entityTypeNId);
            EntityTypeNId = entityTypeNId;
            ArgumentNullException.ThrowIfNull(nId);
            NId = nId;
            ArgumentNullException.ThrowIfNull(numberingPatternParts);
            NumberingPatternParts = numberingPatternParts;
        }

        /// <summary>
        /// The natural key identifier of the entity where the Numbering Pattern will be used.Maximum
        /// length: 255.
        /// </summary>
        public string EntityTypeNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Numbering Pattern. Maximum length is 255.
        /// </summary>
        public string NId { get; init; }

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
        public List<NumberingPatternPartsParameterType> NumberingPatternParts { get; init; }

        /// <summary>
        /// -. Maximum length is 255.
        /// </summary>
        public string? DestinationProperty { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateNumberingPattern.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Numbering Pattern created.
        /// </summary>
        public Guid? NumberingPatternId { get; init; }
    }
}
