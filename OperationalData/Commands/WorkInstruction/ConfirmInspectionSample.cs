namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Confirms the retrieved Inspection sample value. Once confirmed, the value cannot be changed anymore.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class ConfirmInspectionSample
    : AppCommandBase<ConfirmInspectionSample, ConfirmInspectionSample.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ConfirmInspectionSample(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ConfirmInspectionSample.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inspectionSampleId">
        /// Identifier of the Inspection sample to be confirmed.
        /// </param>
        public Request(Guid inspectionSampleId)
        {
            InspectionSampleId = inspectionSampleId;
        }

        /// <summary>
        /// Identifier of the Inspection sample to be confirmed.
        /// </summary>
        public Guid InspectionSampleId { get; }
    }
}
