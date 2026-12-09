using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates a multiple or a submultiple Unit of Measure.
/// </summary>
public sealed class UpdateMultipleOrSubmultipleUoM
    : ReferenceCommandBase<UpdateMultipleOrSubmultipleUoM, UpdateMultipleOrSubmultipleUoM.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateMultipleOrSubmultipleUoM(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateMultipleOrSubmultipleUoM.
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
        /// The primary key identifier of the multiple or submultiple Unit of Measure to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The name assigned to the multiple or submultiple Unit of Measure. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the multiple or submultiple Unit of Measure. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The multiplication factor used in the conversion formula.
        /// </summary>
        public decimal? K1Multiplier { get; init; }
    }
}
