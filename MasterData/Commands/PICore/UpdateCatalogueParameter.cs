using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates an existing instance of a catalog parameter. If the value of an input parameter is empty or null,
/// the respective property of the catalog parameter is not changed. Checks if the given ParameterId exists,
/// otherwise it throws the error 10800. Checks if the given ParameterTargetValue, ParameterToleranceLow,
/// ParameterToleranceHigh, ParameterLimitLow, ParameterLimitHigh values are of the same type than the given
/// ParameterType value, otherwise it throws the error code 10835. If the given Process Definition is
/// different from an already defined Process Definition of the catalog parameter, the command checks:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateCatalogueParameter
    : AppCommandBase<UpdateCatalogueParameter, UpdateCatalogueParameter.Request, UpdateCatalogueParameter.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateCatalogueParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateCatalogueParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="parameterId">
        /// The identifier of the catalog parameter.
        /// </param>
        public Request(Guid parameterId)
        {
            ParameterId = parameterId;
        }

        /// <summary>
        /// The identifier of the catalog parameter.
        /// </summary>
        public Guid ParameterId { get; }

        /// <summary>
        /// The name assigned to the parameter. Maximum length: 255.
        /// </summary>
        public string? ParameterName { get; init; }

        /// <summary>
        /// Additional information on the parameter. Maximum length: 512.
        /// </summary>
        public string? ParameterDescription { get; init; }

        /// <summary>
        /// The default target value of the parameter. Maximum length: 255
        /// </summary>
        public string? ParameterTargetValue { get; init; }

        /// <summary>
        /// The data type of the parameter value.
        /// </summary>
        public SupportedTypes? ParameterType { get; init; }

        /// <summary>
        /// The Unit of Measure used to express the catalog parameter target value. Maximum length: 255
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
    /// The result returned by UpdateCatalogueParameter.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the catalog parameter.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
