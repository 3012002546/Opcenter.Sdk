using Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Updates the existing Work Instruction Step Item Limits.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateStepItemLimits
    : AppCommandBase<UpdateStepItemLimits, UpdateStepItemLimits.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateStepItemLimits(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateStepItemLimits.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="stepItemId">
        /// The primary key identifier of the Work Instruction Step Item.
        /// </param>
        public Request(Guid stepItemId)
        {
            StepItemId = stepItemId;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Step Item.
        /// </summary>
        public Guid StepItemId { get; }

        /// <summary>
        /// The Limits of the Work Instruction Step Item to be updated.
        /// </summary>
        public StepItemLimitValueType? LimitValues { get; init; }
    }
}
