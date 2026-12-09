using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Apps.Reference.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Converts a given quantity (value and UoM) into the corresponding quantity, expressed in the
/// target UoM.
/// </summary>
public sealed class ConvertQuantity
    : ReferenceCommandBase<ConvertQuantity, ConvertQuantity.Request, ConvertQuantity.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public ConvertQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command ConvertQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="sourceQuantity">
        /// The Opcenter SourceQuantity value.
        /// </param>
        /// <param name="targetUoMNId">
        /// The Opcenter TargetUoMNId value.
        /// </param>
        public Request(QuantityParameterType sourceQuantity, string targetUoMNId)
        {
            ArgumentNullException.ThrowIfNull(sourceQuantity);
            SourceQuantity = sourceQuantity;
            ArgumentNullException.ThrowIfNull(targetUoMNId);
            TargetUoMNId = targetUoMNId;
        }

        /// <summary>
        /// The quantity to be converted.
        /// </summary>
        public QuantityParameterType SourceQuantity { get; init; }

        /// <summary>
        /// The natural key identifier of the target UoM. Maximum length is 255.
        /// </summary>
        public string TargetUoMNId { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command ConvertQuantity.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The converted quantity expressed in the target UoM.
        /// </summary>
        public decimal? ConvertedValue { get; init; }
    }
}
