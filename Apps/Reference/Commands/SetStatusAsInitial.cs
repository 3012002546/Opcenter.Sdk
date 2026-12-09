using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Sets the status IsInitial flag to True.
/// </summary>
public sealed class SetStatusAsInitial
    : ReferenceCommandBase<SetStatusAsInitial, SetStatusAsInitial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public SetStatusAsInitial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command SetStatusAsInitial.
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
        /// The primary key identifier of the Status to be set to IsInitial.
        /// </summary>
        public Guid Id { get; init; }
    }
}
