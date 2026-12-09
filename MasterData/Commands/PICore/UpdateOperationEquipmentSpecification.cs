namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates the Sequence number, Requirement Tag and IsMain Properties of the Operation Equipment
/// Specification.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateOperationEquipmentSpecification
    : AppCommandBase<UpdateOperationEquipmentSpecification, UpdateOperationEquipmentSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateOperationEquipmentSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateOperationEquipmentSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operation Equipment Specification that must be updated.
        /// </param>
        /// <param name="sequence">
        /// The new value to be assigned.
        /// </param>
        public Request(Guid id, int sequence)
        {
            Id = id;
            Sequence = sequence;
        }

        /// <summary>
        /// The primary key identifier of the Operation Equipment Specification that must be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new value to be assigned.
        /// </summary>
        public int Sequence { get; }

        /// <summary>
        /// This field is used to indicate Equipments related to each other. Maximum length: Max
        /// </summary>
        public string? SpecificationTag { get; init; }

        /// <summary>
        /// TRUE if the Equipment Specification is the most relevant in the list; FALSE otherwise. This
        /// property applies to Equipment Group only. Only one Equipment Specification can be set as Main.
        /// </summary>
        public bool? IsMain { get; init; }
    }
}
