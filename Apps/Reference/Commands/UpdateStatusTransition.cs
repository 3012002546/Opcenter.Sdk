using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates a Status Transition.
/// </summary>
public sealed class UpdateStatusTransition
    : ReferenceCommandBase<UpdateStatusTransition, UpdateStatusTransition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateStatusTransition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateStatusTransition.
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
        /// The primary key identifier of the Status Transition to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// Flag indicating if the Status Transition will raise an event.
        /// </summary>
        public bool? DoRaiseEvent { get; init; }

        /// <summary>
        /// The primary key identifier of the Target Status.
        /// </summary>
        public Guid? TargetStatusId { get; init; }
    }
}
