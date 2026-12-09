namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Disassociates Equipment From Operation Parameter Specification.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DisassociateEquipmentFromOperationParameterSpecification
    : AppCommandBase<DisassociateEquipmentFromOperationParameterSpecification, DisassociateEquipmentFromOperationParameterSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateEquipmentFromOperationParameterSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateEquipmentFromOperationParameterSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="operationParameterSpecificationIds">
        /// The natural identifier of the Operation Parameter Specification.
        /// </param>
        public Request(List<Guid> operationParameterSpecificationIds)
        {
            ArgumentNullException.ThrowIfNull(operationParameterSpecificationIds);

            OperationParameterSpecificationIds = operationParameterSpecificationIds;
        }

        /// <summary>
        /// The natural identifier of the Operation Parameter Specification.
        /// </summary>
        public List<Guid> OperationParameterSpecificationIds { get; }
    }
}
