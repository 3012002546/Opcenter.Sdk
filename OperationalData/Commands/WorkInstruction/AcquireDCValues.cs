using Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Acquires the value of the Data Collection Items of type Semi-Automatic.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AcquireDCValues
    : AppCommandBase<AcquireDCValues, AcquireDCValues.Request, AcquireDCValues.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AcquireDCValues(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AcquireDCValues.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workInstructionStepItemIds">
        /// The list of the primary key identifier of the Work Instruction Step Items to be acquired.
        /// </param>
        public Request(List<Guid> workInstructionStepItemIds)
        {
            ArgumentNullException.ThrowIfNull(workInstructionStepItemIds);

            WorkInstructionStepItemIds = workInstructionStepItemIds;
        }

        /// <summary>
        /// The list of the primary key identifier of the Work Instruction Step Items to be acquired.
        /// </summary>
        public List<Guid> WorkInstructionStepItemIds { get; }
    }

    /// <summary>
    /// The result returned by AcquireDCValues.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the primary key identifier of the Work Instruction Step Items with the acquired value.
        /// </summary>
        public List<StepItemValueType>? WorkInstructionStepItems { get; init; }
    }
}
