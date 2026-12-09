using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Librarys.UDM_RF.Entities;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates the name and/or the description and/or the color of a Status.
/// </summary>
public sealed class UpdateStatus
    : ReferenceCommandBase<UpdateStatus, UpdateStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateStatus.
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
        /// The primary key identifier of the Status to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The name assigned to the Status. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The color assigned to the Status (in hex code, for example #DF0000). Maximum length is 255.
        /// </summary>
        public string? Color { get; init; }

        /// <summary>
        /// Additional information on the Status. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Flag indicating if the Status is the starting one for the current State Machine.
        /// </summary>
        public bool? IsInitial { get; init; }

        /// <summary>
        /// The outcome assigned to the Status.
        /// </summary>
        public StatusesOutcome? Outcome { get; init; }
    }
}
