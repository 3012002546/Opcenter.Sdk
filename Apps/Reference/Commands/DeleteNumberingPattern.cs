using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Deletes an existing Numbering Pattern.
/// </summary>
public sealed class DeleteNumberingPattern
    : ReferenceCommandBase<DeleteNumberingPattern, DeleteNumberingPattern.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public DeleteNumberingPattern(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command DeleteNumberingPattern.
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
        /// The primary key identifier of the Numbering Pattern to be deleted.
        /// </summary>
        public Guid Id { get; init; }
    }
}
