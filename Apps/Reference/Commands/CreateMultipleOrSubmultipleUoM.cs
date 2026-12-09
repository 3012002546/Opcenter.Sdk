using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Apps.Reference.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Creates a multiple or submultiple Unit of Measure, linked to a given Base Unit of Measure
/// </summary>
public sealed class CreateMultipleOrSubmultipleUoM
    : ReferenceCommandBase<CreateMultipleOrSubmultipleUoM, CreateMultipleOrSubmultipleUoM.Request, CreateMultipleOrSubmultipleUoM.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public CreateMultipleOrSubmultipleUoM(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command CreateMultipleOrSubmultipleUoM.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="nId">
        /// The Opcenter NId value.
        /// </param>
        /// <param name="baseUoMId">
        /// The Opcenter BaseUoMId value.
        /// </param>
        public Request(string nId, Guid baseUoMId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            NId = nId;
            BaseUoMId = baseUoMId;
        }

        /// <summary>
        /// The natural key identifier of the multiple or submultiple Unit of Measure. Maximum length is 255.
        /// </summary>
        public string NId { get; init; }

        /// <summary>
        /// The name assigned to the multiple or submultiple Unit of Measure. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the multiple or submultiple Unit of Measure. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The primary key identifier of the Base Unit of Measure.
        /// </summary>
        public Guid BaseUoMId { get; init; }

        /// <summary>
        /// The conversion factor between multiple or submultiple Unit of Measure and the Base Unit of
        /// Measure.
        /// </summary>
        public UoMFactorParameterType? UoMFactor { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command CreateMultipleOrSubmultipleUoM.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new multiple or submultiple Unit of Measure.
        /// </summary>
        public Guid? UoMId { get; init; }
    }
}
