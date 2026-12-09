using Opcenter.Sdk.OperationalData.Entitys.Types.WorkInstruction.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Get Section and Step details for Work Instruction Instance
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetDetailsForInstanceViewer
    : ReadingFunctionBase<GetDetailsForInstanceViewer, GetDetailsForInstanceViewer.Request, GetDetailsForInstanceViewer.Response>
{
    private GetDetailsForInstanceViewer()
    {
    }

    /// <summary>
    /// Input parameters for GetDetailsForInstanceViewer.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction of which the model needs to be retrieved.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction of which the model needs to be retrieved.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// One record returned by GetDetailsForInstanceViewer.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The primary key identifier of the Work Instruction Instance.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// Natural key identifier of the Work Instruction Instance. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The title of the Work Instruction Instance. Maximum length: 255
        /// </summary>
        public string? Title { get; init; }

        /// <summary>
        /// Flag indicating whether the Work Instruction Instance has been completed (True) or not (False).
        /// </summary>
        public bool? IsCompleted { get; init; }

        /// <summary>
        /// Indicates the name of the user who completes the Work instruction Instance. Maximum length: 255
        /// </summary>
        public string? CompletedBy { get; init; }

        /// <summary>
        /// Indicates the Sequence number when a new Work instruction Instance is added.
        /// </summary>
        public List<StepParameterType>? Steps { get; init; }

        /// <summary>
        /// Indicates the steps of the Work Instruction Instance.
        /// </summary>
        public int? Sequence { get; init; }
    }
}
