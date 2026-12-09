namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Associates Equipment Configuration or Equipment Specification to Operation Parameter Specification.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateEquipmentWithOperationParameterSpecification
    : AppCommandBase<AssociateEquipmentWithOperationParameterSpecification, AssociateEquipmentWithOperationParameterSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateEquipmentWithOperationParameterSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateEquipmentWithOperationParameterSpecification.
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
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The natural identifier of the Operation Parameter Specification.
        /// </summary>
        public List<Guid> OperationParameterSpecificationIds { get; }
    }
}
