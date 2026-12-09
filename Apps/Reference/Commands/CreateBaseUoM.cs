using Opcenter.Sdk.Apps.Reference.Commands.Base;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a Base Unit of Measure, linked to the given UoM Dimension.
/// </summary>
public sealed class CreateBaseUoM
    : ReferenceCommandBase<CreateBaseUoM, CreateBaseUoM.Request, CreateBaseUoM.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateBaseUoM(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateBaseUoM.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="nId">
        /// The Opcenter NId value.
        /// </param>
        /// <param name="uoMDimensionId">
        /// The Opcenter UoMDimensionId value.
        /// </param>
        public Request(string nId, Guid uoMDimensionId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            NId = nId;
            UoMDimensionId = uoMDimensionId;
        }

        /// <summary>
        /// The natural key identifier of the Base Unit of Measure. Maximum length is 255.
        /// </summary>
        public string NId { get; init; }

        /// <summary>
        /// The name assigned to the Base Unit of Measure. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Base Unit of Measure. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The primary key identifier of the UoM Dimension.
        /// </summary>
        public Guid UoMDimensionId { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateBaseUoM.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Base Unit of Measure.
        /// </summary>
        public Guid? UoMId { get; init; }
    }
}
