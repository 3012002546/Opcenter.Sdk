using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Librarys.UDM_RF.Entities;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates the name and/or description and/or color of a Status Definition.
/// </summary>
public sealed class UpdateStatusDefinition
    : ReferenceCommandBase<UpdateStatusDefinition, UpdateStatusDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateStatusDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateStatusDefinition.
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
        /// The primary key identifier of the Status Definition to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The name assigned to the Status Definition. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The color assigned to the Status Definition (in hex code, for example #DF0000). Maximum length is /// 255.
        /// </summary>
        public string? Color { get; init; }

        /// <summary>
        /// Additional information on the Status Definition. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The outcome assigned to the Status Definition.
        /// </summary>
        public StatusesOutcome? Outcome { get; init; }
    }
}
