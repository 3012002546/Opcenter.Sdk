using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Deletes an existing Status Transition.
/// </summary>
public sealed class DeleteStatusTransition
    : ReferenceCommandBase<DeleteStatusTransition, DeleteStatusTransition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public DeleteStatusTransition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command DeleteStatusTransition.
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
        /// The primary key identifier of the Status Transition to be deleted.
        /// </summary>
        public Guid Id { get; init; }
    }
}
