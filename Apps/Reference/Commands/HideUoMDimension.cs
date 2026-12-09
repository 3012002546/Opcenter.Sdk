using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Hides a Unit of Measure Dimension by setting the attribute IsHidden to True.
/// </summary>
public sealed class HideUoMDimension
    : ReferenceCommandBase<HideUoMDimension, HideUoMDimension.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public HideUoMDimension(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command HideUoMDimension.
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
        /// The primary key identifier of the UoM Dimension to be hidden.
        /// </summary>
        public Guid Id { get; init; }
    }
}
