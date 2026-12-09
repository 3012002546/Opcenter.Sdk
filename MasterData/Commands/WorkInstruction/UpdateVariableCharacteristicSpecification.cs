using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates the Variable Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateVariableCharacteristicSpecification
    : AppCommandBase<UpdateVariableCharacteristicSpecification, UpdateVariableCharacteristicSpecification.Request, UpdateVariableCharacteristicSpecification.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateVariableCharacteristicSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateVariableCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// Identifier of the Variable Characteristic Specification to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// Name of the Variable Characteristic Specification to be updated. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Variable Characteristic Specification to be updated. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Context of the Variable Characteristic Specification to be updated.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext? Context { get; init; }

        /// <summary>
        /// Criticality of the Variable Characteristic Specification to be updated. Maximum length: 255
        /// </summary>
        public string? Criticality { get; init; }

        /// <summary>
        /// Nominal Value if the Variable Characteristic Specification to be updated.
        /// </summary>
        public QuantityParameterType? NominalValue { get; init; }

        /// <summary>
        /// Upper Tolerance of the Variable Characteristic Specification to be updated.
        /// </summary>
        public QuantityParameterType? UpperTolerance { get; init; }

        /// <summary>
        /// Lower tolerance of the Variable Characteristic Specification to be updated.
        /// </summary>
        public QuantityParameterType? LowerTolerance { get; init; }

        /// <summary>
        /// Identifier of the Variable Characteristic Specification to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// List of Characteristic Failure Association to be added to the Variable Characteristic
        /// Specification.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicFailureAssociation>? FailureAssociations { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateVariableCharacteristicSpecification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Variable Characteristic Failure Associations.
        /// </summary>
        public List<Guid>? FailureAssociationIds { get; init; }
    }
}
