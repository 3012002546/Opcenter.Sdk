using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a new UoM Factor which defines the conversion between a source Unit of Measure and a
/// target Unit of Measure.
/// </summary>
public sealed class CreateUoMFactor
    : ReferenceCommandBase<CreateUoMFactor, CreateUoMFactor.Request, CreateUoMFactor.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateUoMFactor(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateUoMFactor.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="targetUoMId">
        /// The Opcenter TargetUoMId value.
        /// </param>
        /// <param name="sourceUoMId">
        /// The Opcenter SourceUoMId value.
        /// </param>
        public Request(Guid targetUoMId, Guid sourceUoMId)
        {
            TargetUoMId = targetUoMId;
            SourceUoMId = sourceUoMId;
        }

        /// <summary>
        /// Multiplication factor used in the conversion formula.
        /// </summary>
        public decimal? K0Multiplier { get; init; }

        /// <summary>
        /// Addend parameter used in the conversion formula.
        /// </summary>
        public decimal? Addend { get; init; }

        /// <summary>
        /// Multiplication factor used in the conversion formula.
        /// </summary>
        public decimal? K1Multiplier { get; init; }

        /// <summary>
        /// Exponent parameter used in the conversion formula.
        /// </summary>
        public short? Exponent { get; init; }

        /// <summary>
        /// The primary key identifier of the target Unit of Measure.
        /// </summary>
        public Guid TargetUoMId { get; init; }

        /// <summary>
        /// The primary key identifier of the source Unit of Measure.
        /// </summary>
        public Guid SourceUoMId { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateUoMFactor.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new UoM Factor.
        /// </summary>
        public Guid? UoMFactorId { get; init; }
    }
}
