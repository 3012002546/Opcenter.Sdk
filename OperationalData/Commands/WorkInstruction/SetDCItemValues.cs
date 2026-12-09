using Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Sets the value of the Work Instruction Step Items.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SetDCItemValues
    : AppCommandBase<SetDCItemValues, SetDCItemValues.Request, SetDCItemValues.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetDCItemValues(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetDCItemValues.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workInstructionStepItems">
        /// The list of the primary key identifier of the Work Instruction Step Items with the value needs to
        /// be set.
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts.StepItemValueType> workInstructionStepItems)
        {
            ArgumentNullException.ThrowIfNull(workInstructionStepItems);

            WorkInstructionStepItems = workInstructionStepItems;
        }

        /// <summary>
        /// The list of the primary key identifier of the Work Instruction Step Items with the value needs to
        /// be set.
        /// </summary>
        public List<StepItemValueType> WorkInstructionStepItems { get; }
    }

    /// <summary>
    /// The result returned by SetDCItemValues.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Information of the items voilating the limits.
        /// </summary>
        public List<string>? ItemValueOutOfSpecificationMessages { get; init; }
    }
}
