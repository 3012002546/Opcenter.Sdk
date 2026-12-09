namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Create Sample
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AddInspectionSample
    : AppCommandBase<AddInspectionSample, AddInspectionSample.Request, AddInspectionSample.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddInspectionSample(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddInspectionSample.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionAcquisitionContextId">
        /// -
        /// </param>
        /// <param name="mTUNId">
        /// - Maximum length: 255
        /// </param>
        public Request(Guid inspectionAcquisitionContextId, string mTUNId)
        {
            ArgumentNullException.ThrowIfNull(mTUNId);

            InspectionAcquisitionContextId = inspectionAcquisitionContextId;
            MTUNId = mTUNId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid InspectionAcquisitionContextId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string MTUNId { get; }
    }

    /// <summary>
    /// The result returned by AddInspectionSample.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }
    }
}
