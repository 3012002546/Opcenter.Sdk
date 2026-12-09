using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Apps.Reference.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates a Unit of Measure Dimension.
/// </summary>
public sealed class UpdateUoMDimension
    : ReferenceCommandBase<UpdateUoMDimension, UpdateUoMDimension.Request, UpdateUoMDimension.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateUoMDimension(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateUoMDimension.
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
        /// The primary key identifier of the Unit of Measure Dimension to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The name assigned to the Unit of Measure Dimension. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Unit of Measure Dimension. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// List of the Base Unit of Measures to be added.
        /// </summary>
        public List<BaseUoMParameterType>? BaseUoMs { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command UpdateUoMDimension.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Base Units of Measure.
        /// </summary>
        public List<Guid>? BaseUoMIds { get; init; }
    }
}
