using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a Status Transition Definition.
/// </summary>
public sealed class CreateStatusTransitionDefinition
    : ReferenceCommandBase<CreateStatusTransitionDefinition, CreateStatusTransitionDefinition.Request, CreateStatusTransitionDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateStatusTransitionDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateStatusTransitionDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="verb">
        /// The Opcenter Verb value.
        /// </param>
        public Request(string verb)
        {
            ArgumentNullException.ThrowIfNull(verb);
            Verb = verb;
        }

        /// <summary>
        /// Defines the action to move from one Status to another one. Maximum length is 255.
        /// </summary>
        public string Verb { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateStatusTransitionDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the created Status Transition Definition.
        /// </summary>
        public Guid? StatusTransitionDefinitionId { get; init; }
    }
}
