using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Moves a Numbering Pattern Part within the Numbering Pattern sequence in accordance to the
/// specified shift value.
/// </summary>
public sealed class MoveNumberingPatternPart
    : ReferenceCommandBase<MoveNumberingPatternPart, MoveNumberingPatternPart.Request, MoveNumberingPatternPart.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public MoveNumberingPatternPart(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command MoveNumberingPatternPart.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The primary key identifier of the Numbering Pattern Part to be moved.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// Value by which to shift the Numbering Pattern Part. A positive value (+1) moves the Numbering
        /// Pattern Part down the Numbering Pattern sequence, instead a negative value (-1) moves it
        /// up.Range: from -1 to 1.
        /// </summary>
        public int? Shift { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command MoveNumberingPatternPart.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -.
        /// </summary>
        public Guid? NumberingPatternPartId { get; init; }
    }
}
