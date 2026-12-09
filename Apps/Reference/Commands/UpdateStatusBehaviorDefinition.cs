using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates the name and/or description of a Status Behavior Definition.
/// </summary>
public sealed class UpdateStatusBehaviorDefinition
    : ReferenceCommandBase<UpdateStatusBehaviorDefinition, UpdateStatusBehaviorDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateStatusBehaviorDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateStatusBehaviorDefinition.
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
        /// The primary key identifier of the Status Behavior Definition to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The name assigned to the Status Behavior Definition. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Status Behavior Definition. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
