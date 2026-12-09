using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates a new instance of a catalog parameter. You�should�specify the Unit of Measure of the Parameter you
/// are defining only if you set�ParameterType�to�Quantity. Choosing another�ParameterType�and setting
/// the�ParameterUoMNId�value could lead to inconsistencies when the parameter is imported�as�Process
/// Definition Parameter�from catalog. Checks if the given ParameterNId exists, otherwise throws the error
/// 10801. If it exists, it verifies that there is only one respective catalog parameter, otherwise it throws
/// the error 10802. If the value of ParameterType is "Quantity", it verifies that there is a Unit of Measure;
/// otherwise it throws the error 10007. Checks if the given ParameterUoMNId exists, otherwise it throws the
/// error 10803. Checks if the given ParameterTargetValue, ParameterToleranceLow, ParameterToleranceHigh,
/// ParameterLimitLow, ParameterLimitHigh values are of the same type than the given ParameterType value,
/// otherwise it throws the error code 10835. If the given ProcessDefinitionNId isn't null or empty, checks if
/// it exists, otherwise it throws the error 11210. If the given ProcessDefinitionRevision isn't null or
/// empty, the command controls that this value exists for the given ProcessDefinitionNId; otherwise it throws
/// the error 10895.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateCatalogueParameter
    : AppCommandBase<CreateCatalogueParameter, CreateCatalogueParameter.Request, CreateCatalogueParameter.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateCatalogueParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateCatalogueParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="parameterNId">
        /// The natural identifier of the catalog parameter. Maximum length: 255
        /// </param>
        public Request(string parameterNId)
        {
            ArgumentNullException.ThrowIfNull(parameterNId);

            ParameterNId = parameterNId;
        }

        /// <summary>
        /// The natural identifier of the catalog parameter. Maximum length: 255
        /// </summary>
        public string ParameterNId { get; }

        /// <summary>
        /// The name assigned to the catalog parameter. Maximum length: 255.
        /// </summary>
        public string? ParameterName { get; init; }

        /// <summary>
        /// Additional information on the catalog parameter. Maximum length: 512.
        /// </summary>
        public string? ParameterDescription { get; init; }

        /// <summary>
        /// The default target value of the parameter. Maximum length: 255
        /// </summary>
        public string? ParameterTargetValue { get; init; }

        /// <summary>
        /// The data type of the parameter. If empty the data type is set to String
        /// </summary>
        public SupportedTypes? ParameterType { get; init; }

        /// <summary>
        /// The Unit of Measure used to express the target value of the parameter. Maximum length: 255
        /// </summary>
        public string? ParameterUoMNId { get; init; }

        /// <summary>
        /// Lowest limit of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitLow { get; init; }

        /// <summary>
        /// Lowest tolerance of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceLow { get; init; }

        /// <summary>
        /// Highest tolerance of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceHigh { get; init; }

        /// <summary>
        /// Highest limit of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitHigh { get; init; }

        /// <summary>
        /// Specifies if the target value must be scaled (according to the Order or Work Master/Work Order
        /// quantity) before to start the process.
        /// </summary>
        public bool? IsScaled { get; init; }

        /// <summary>
        /// Defines if the limits and tolerances are expressed in % instead of the value of ParameterUoMNId.
        /// </summary>
        public bool? IsLimitsInPercentage { get; init; }

        /// <summary>
        /// The Process Definition corresponding to the Process Definition of deviation to launch if any limit
        /// is reached during the process. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionNId { get; init; }

        /// <summary>
        /// Revision of the Process Definition. An empty field implies the use of the current revision of the
        /// Process Definition. Maximum length: 128.
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// Indicates that the current revision of the given Process Definition will be retrieved during
        /// runtime. If set to true, any previous value of the property ProcessDefinitionRevision will be
        /// deleted.
        /// </summary>
        public bool? SetToUseCurrentRevisionOfProcessDefinition { get; init; }

        /// <summary>
        /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced
        /// to generate Production History Record.
        /// </summary>
        public bool? TraceChangeDetails { get; init; }
    }

    /// <summary>
    /// The result returned by CreateCatalogueParameter.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the catalog parameter that has been created.
        /// </summary>
        public Guid? ParameterId { get; init; }
    }
}
