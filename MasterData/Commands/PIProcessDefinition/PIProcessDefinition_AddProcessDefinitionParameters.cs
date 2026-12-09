using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.PIProcessDefinition;

/// <summary>
/// Imports a Catalog Parameter into a Process Definition. The command creates one to many Process Definition
/// parameters depending on the given argument: CreateTargetValueParameterOnly. The command either creates one
/// Process Definition initiated with the Target Value of the Catalog Parameter. Or it can additionaly create
/// one Process Definition parameter for each limit and tolerance in addition to the parameter holding the
/// Target Value. Note that no Parameter is created at all if you set CreateActualValueParameterOnly to true
/// and CreateActualValueParameter to false (by definition).
/// </summary>
[OpcenterApp(OpcenterApps.PIProcessDefinition)]
public sealed class PIProcessDefinition_AddProcessDefinitionParameters
    : AppCommandBase<PIProcessDefinition_AddProcessDefinitionParameters, PIProcessDefinition_AddProcessDefinitionParameters.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIProcessDefinition_AddProcessDefinitionParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIProcessDefinition_AddProcessDefinitionParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The Opcenter Id input field.
        /// </param>
        /// <param name="parameterNId">
        /// The Opcenter ParameterNId input field. Maximum length: 255.
        /// </param>
        /// <param name="direction">
        /// The Opcenter Direction input field.
        /// </param>
        /// <param name="isReadOnly">
        /// The Opcenter IsReadOnly input field.
        /// </param>
        /// <param name="parameterType">
        /// The Opcenter ParameterType input field.
        /// </param>
        /// <param name="createActualValueParameterOnly">
        /// The Opcenter CreateActualValueParameterOnly input field.
        /// </param>
        public Request(
            Guid id,
            string parameterNId,
            Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts.TaskDefinitionParameterDirections direction,
            bool isReadOnly,
            Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types.SupportedTypes parameterType,
            bool createActualValueParameterOnly)
        {
            ArgumentNullException.ThrowIfNull(parameterNId);

            Id = id;
            ParameterNId = parameterNId;
            Direction = direction;
            IsReadOnly = isReadOnly;
            ParameterType = parameterType;
            CreateActualValueParameterOnly = createActualValueParameterOnly;
        }

        /// <summary>
        /// The Opcenter Id input field.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Opcenter ParameterNId input field. Maximum length: 255.
        /// </summary>
        public string ParameterNId { get; }

        /// <summary>
        /// The Opcenter Direction input field.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts.TaskDefinitionParameterDirections Direction { get; }

        /// <summary>
        /// The Opcenter IsReadOnly input field.
        /// </summary>
        public bool IsReadOnly { get; }

        /// <summary>
        /// The Opcenter ParameterName input field. Maximum length: 255.
        /// </summary>
        public string? ParameterName { get; init; }

        /// <summary>
        /// The Opcenter ParameterDescription input field. Maximum length: 512.
        /// </summary>
        public string? ParameterDescription { get; init; }

        /// <summary>
        /// The Opcenter ParameterTargetValue input field. Maximum length: 255.
        /// </summary>
        public string? ParameterTargetValue { get; init; }

        /// <summary>
        /// The Opcenter ParameterType input field.
        /// </summary>
        public SupportedTypes ParameterType { get; }

        /// <summary>
        /// The Opcenter ParameterUoMNId input field. Maximum length: 255.
        /// </summary>
        public string? ParameterUoMNId { get; init; }

        /// <summary>
        /// The Opcenter ParameterLimitLow input field. Maximum length: 255.
        /// </summary>
        public string? ParameterLimitLow { get; init; }

        /// <summary>
        /// The Opcenter ParameterToleranceLow input field. Maximum length: 255.
        /// </summary>
        public string? ParameterToleranceLow { get; init; }

        /// <summary>
        /// The Opcenter ParameterToleranceHigh input field. Maximum length: 255.
        /// </summary>
        public string? ParameterToleranceHigh { get; init; }

        /// <summary>
        /// The Opcenter ParameterLimitHigh input field. Maximum length: 255.
        /// </summary>
        public string? ParameterLimitHigh { get; init; }

        /// <summary>
        /// The Opcenter IsScaled input field.
        /// </summary>
        public bool? IsScaled { get; init; }

        /// <summary>
        /// The Opcenter IsLimitsInPercentage input field.
        /// </summary>
        public bool? IsLimitsInPercentage { get; init; }

        /// <summary>
        /// The Opcenter CreateActualValueParameterOnly input field.
        /// </summary>
        public bool CreateActualValueParameterOnly { get; }

        /// <summary>
        /// The Opcenter CreateActualValueParameter input field.
        /// </summary>
        public bool? CreateActualValueParameter { get; init; }
    }
}
