using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a Variable Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateVariableCharacteristicSpecification
    : AppCommandBase<CreateVariableCharacteristicSpecification, CreateVariableCharacteristicSpecification.Request, CreateVariableCharacteristicSpecification.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateVariableCharacteristicSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateVariableCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// Natural Identifier of the Variable Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="context">
        /// Context of the Variable Characteristic Specification.
        /// </param>
        /// <param name="criticality">
        /// Criticality of the Variable Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="uId">
        /// Unique Identifier of the Variable Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="nominalValue">
        /// Nominal Value of the Variable Characteristic Specification.
        /// </param>
        /// <param name="revision">
        /// Revision of the Variable Characteristic Specification. Maximum length: 128.
        /// </param>
        public Request(
            string nId,
            Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext context,
            string criticality,
            string uId,
            Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType nominalValue,
            string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(criticality);
            ArgumentNullException.ThrowIfNull(uId);
            ArgumentNullException.ThrowIfNull(nominalValue);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Context = context;
            Criticality = criticality;
            UId = uId;
            NominalValue = nominalValue;
            Revision = revision;
        }

        /// <summary>
        /// Natural Identifier of the Variable Characteristic Specification. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Name of the Variable Characteristic Specification. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Variable Characteristic Specification. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Context of the Variable Characteristic Specification.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext Context { get; }

        /// <summary>
        /// Criticality of the Variable Characteristic Specification. Maximum length: 255
        /// </summary>
        public string Criticality { get; }

        /// <summary>
        /// Unique Identifier of the Variable Characteristic Specification. Maximum length: 255
        /// </summary>
        public string UId { get; }

        /// <summary>
        /// Nominal Value of the Variable Characteristic Specification.
        /// </summary>
        public QuantityParameterType NominalValue { get; }

        /// <summary>
        /// Upper Toleration of the Variable Characteristic Specification.
        /// </summary>
        public QuantityParameterType? UpperTolerance { get; init; }

        /// <summary>
        /// Lower Toleration of the Variable Characteristic Specification.
        /// </summary>
        public QuantityParameterType? LowerTolerance { get; init; }

        /// <summary>
        /// Revision of the Variable Characteristic Specification. Maximum length: 128.
        /// </summary>
        public string Revision { get; }
    }

    /// <summary>
    /// The result returned by CreateVariableCharacteristicSpecification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Variable Characteristic Specification.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
