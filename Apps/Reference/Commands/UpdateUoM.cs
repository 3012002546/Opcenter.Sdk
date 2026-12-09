using Opcenter.Sdk.Apps.Reference.Commands.Base;
using Opcenter.Sdk.Apps.Reference.Commands.Parameters;

namespace Opcenter.Sdk.Apps.Reference.Commands;

/// <summary>
/// Updates a Unit of Measure.
/// </summary>
public sealed class UpdateUoM
    : ReferenceCommandBase<UpdateUoM, UpdateUoM.Request, UpdateUoM.Response>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public UpdateUoM(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the Reference App command UpdateUoM.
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
        /// The primary key identifier of the Unit of Measure to be updated.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The name assigned to the Unit of Measure. Maximum length is 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// List of Multiple or Submultiple UoMs related to the current base UoM.
        /// </summary>
        public List<MultipleOrSubmultipleUoMParameterType>? MultipleOrSubmultipleUoMList { get; init; }

        /// <summary>
        /// Additional information on the Unit of Measure. Maximum length is 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// Output of the Reference App command UpdateUoM.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of primary key identifiers of the Multiple or Submultiple UoMs related to the updated
        /// base UoM.
        /// </summary>
        public List<Guid>? MultipleOrSubmultipleUoMIdList { get; init; }
    }
}
