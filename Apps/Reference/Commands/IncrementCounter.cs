using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Increments the previous value of the Counter.
/// </summary>
public sealed class IncrementCounter
    : ReferenceCommandBase<IncrementCounter, IncrementCounter.Request, IncrementCounter.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public IncrementCounter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command IncrementCounter.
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
        /// The primary key identifier of the Counter to be incremented.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The value by which the Counter has to be incremented. If it is not set, the default value set
        /// on creation of the Counter will be used.
        /// </summary>
        public long? Increment { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command IncrementCounter.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The incremented value of the Counter.
        /// </summary>
        public long? IncrementedValue { get; init; }

        /// <summary>
        /// The incremented value of the Counter is formatted in accordance to the configured Leading
        /// Zeros behavior. Maximum length is 255.
        /// </summary>
        public string? FormattedIncrementedValue { get; init; }
    }
}
