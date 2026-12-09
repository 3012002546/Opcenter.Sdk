using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Removes the read-only setting from the Status Definition by setting the attribute IsFrozen to
/// False.
/// </summary>
public sealed class UnfreezeStatusDefinition
    : ReferenceCommandBase<UnfreezeStatusDefinition, UnfreezeStatusDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UnfreezeStatusDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UnfreezeStatusDefinition.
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
        /// The primary key identifier of the Status Definition.
        /// </summary>
        public Guid Id { get; init; }
    }
}
