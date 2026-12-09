using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Configures a Status Transition Definition to be read-only by setting the attribute IsFrozen to
/// True.
/// </summary>
public sealed class FreezeStatusTransitionDefinition
    : ReferenceCommandBase<FreezeStatusTransitionDefinition, FreezeStatusTransitionDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public FreezeStatusTransitionDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command FreezeStatusTransitionDefinition.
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
        /// The primary key identifier of the Status Definition Transition.
        /// </summary>
        public Guid Id { get; init; }
    }
}
