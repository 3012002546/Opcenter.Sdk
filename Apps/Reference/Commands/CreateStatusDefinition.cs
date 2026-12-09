using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Librarys.UDM_RF.Entities;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a new Status Definition.
/// </summary>
public sealed class CreateStatusDefinition
    : ReferenceCommandBase<CreateStatusDefinition, CreateStatusDefinition.Request, CreateStatusDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateStatusDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateStatusDefinition.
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
        /// The natural key identifier of the new Status Definition. If it already exists, the operation
        /// will fail. Maximum length is 255.
        /// </summary>
        public string NId { get; init; }

        /// <summary>
        /// The name assigned to the new Status Definition. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The color assigned to the new Status Definition (in hex code, for example #DF0000).Maximum
        /// length: 255.
        /// </summary>
        public string? Color { get; init; }

        /// <summary>
        /// Additional information on the new Status Definition. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The outcome associated to the new Status Definition.
        /// </summary>
        public StatusesOutcome? Outcome { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateStatusDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Status Definition.
        /// </summary>
        public Guid? StatusDefinitionId { get; init; }
    }
}
