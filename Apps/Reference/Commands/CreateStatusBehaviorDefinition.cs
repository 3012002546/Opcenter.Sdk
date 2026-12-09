using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a new Status Behavior Definition.
/// </summary>
public sealed class CreateStatusBehaviorDefinition
    : ReferenceCommandBase<CreateStatusBehaviorDefinition, CreateStatusBehaviorDefinition.Request, CreateStatusBehaviorDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateStatusBehaviorDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateStatusBehaviorDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="nId">
        /// The Opcenter NId value.
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Status Behavior Definition. Maximum length is 255.
        /// </summary>
        public string NId { get; init; }

        /// <summary>
        /// The name assigned to the Status Behavior Definition. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Status Behavior Definition. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateStatusBehaviorDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Status Behavior Definition.
        /// </summary>
        public Guid? StatusBehaviorDefinitionId { get; init; }
    }
}
