using Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Sets the value of Acquisition Behavior of the Work Instruction Step Items.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SetAcquisitionBehavior
    : AppCommandBase<SetAcquisitionBehavior, SetAcquisitionBehavior.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetAcquisitionBehavior(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetAcquisitionBehavior.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="items">
        /// The list of the primary key identifier of the Work Instruction Step Items with their respective
        /// Acquisition Behavior value.
        /// </param>
        public Request(List<AcquistionParameterType> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            Items = items;
        }

        /// <summary>
        /// The list of the primary key identifier of the Work Instruction Step Items with their respective
        /// Acquisition Behavior value.
        /// </summary>
        public List<AcquistionParameterType> Items { get; }
    }
}
