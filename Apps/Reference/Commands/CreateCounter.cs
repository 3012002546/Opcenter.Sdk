using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a new Counter based on the specified arguments.
/// </summary>
public sealed class CreateCounter
    : ReferenceCommandBase<CreateCounter, CreateCounter.Request, CreateCounter.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateCounter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateCounter.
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
        /// The natural key identifier of the Counter. Maximum length is 255.
        /// </summary>
        public string NId { get; init; }

        /// <summary>
        /// The name assigned to the Counter. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Counter. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The lowest starting value of the Counter.Range: from 0 to 9223372036854775807.
        /// </summary>
        public long? Seed { get; init; }

        /// <summary>
        /// The incremental value added to the previous value of the Counter. Only positive values are
        /// supported.Range: from 0 to 9223372036854775807.
        /// </summary>
        public long? Increment { get; init; }

        /// <summary>
        /// The highest value to be reached before the Counter is reset. If not specified, it is never
        /// reset and a possible overfloat error can be raised.Range: from 0 to 9223372036854775807.
        /// </summary>
        public long? MaxValue { get; init; }

        /// <summary>
        /// Enables zeros to be added before the first nonzero digit in a numeric string.
        /// </summary>
        public bool? LeadingZeros { get; init; }

        /// <summary>
        /// Defines when the reset takes place. Date format can be one of the following: "yyyy-ww",
        /// "yyyy", "yyyy-MM", "MM", "ww", "dd". The default value: an empty stringMaximum length: 255.
        /// </summary>
        public string? TimeBasedReset { get; init; }

        /// <summary>
        /// Enables a counter to be transactional when set as True. The default value is False.
        /// </summary>
        public bool? IsTransactional { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateCounter.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Counter created.
        /// </summary>
        public Guid? CounterId { get; init; }
    }
}
