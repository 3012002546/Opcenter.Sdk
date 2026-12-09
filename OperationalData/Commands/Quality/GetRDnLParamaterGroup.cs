namespace Opcenter.Sdk.OperationalData.Commands.Quality;

/// <summary>
/// Fetches the parameter group details of the result parameters, for a Sample, from Opcenter Laboratory.
/// </summary>
[OpcenterApp(OpcenterApps.Quality)]
public sealed class GetRDnLParamaterGroup
    : AppCommandBase<GetRDnLParamaterGroup, GetRDnLParamaterGroup.Request, GetRDnLParamaterGroup.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetRDnLParamaterGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetRDnLParamaterGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="rDnLSampleId">
        /// The identifier of the Sample for which parameter group details are being fetched. Maximum length:
        /// 255
        /// </param>
        /// <param name="taskId">
        /// The natural identifier of the Quality Task associated to creation of Sample.
        /// </param>
        public Request(string rDnLSampleId, Guid taskId)
        {
            ArgumentNullException.ThrowIfNull(rDnLSampleId);

            RDnLSampleId = rDnLSampleId;
            TaskId = taskId;
        }

        /// <summary>
        /// The identifier of the Sample for which parameter group details are being fetched. Maximum length:
        /// 255
        /// </summary>
        public string RDnLSampleId { get; }

        /// <summary>
        /// The natural identifier of the Quality Task associated to creation of Sample.
        /// </summary>
        public Guid TaskId { get; }
    }

    /// <summary>
    /// The result returned by GetRDnLParamaterGroup.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// (For internal use) An identifier of the parameter group defined by Opcenter laboratory for a
        /// Sample. Maximum length: 255
        /// </summary>
        public string? ParameterGroupId { get; init; }

        /// <summary>
        /// (For internal use) The node to which the parameter group belongs, defined by Opcenter Laboratory
        /// for a Sample. Maximum length: 255
        /// </summary>
        public string? ParameterNode { get; init; }
    }
}
