using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates a UoM Factor.
/// </summary>
public sealed class UpdateUoMFactor
    : ReferenceCommandBase<UpdateUoMFactor, UpdateUoMFactor.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateUoMFactor(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateUoMFactor.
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
        /// The primary key identifier of the UoM Factor to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The multiplication factor used in the conversion formula.
        /// </summary>
        public decimal? K0Multiplier { get; init; }

        /// <summary>
        /// The addend parameter used in the conversion formula.
        /// </summary>
        public decimal? Addend { get; init; }

        /// <summary>
        /// The multiplication factor used in the conversion formula.
        /// </summary>
        public decimal? K1Multiplier { get; init; }

        /// <summary>
        /// The exponent parameter used in the conversion formula.
        /// </summary>
        public short? Exponent { get; init; }
    }
}
