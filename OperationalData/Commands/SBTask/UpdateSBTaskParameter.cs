namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Updates the value of one or more properties of a specific SBTaskParameter.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class UpdateSBTaskParameter
    : AppCommandBase<UpdateSBTaskParameter, UpdateSBTaskParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSBTaskParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSBTaskParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the SBTaskParameter.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the SBTaskParameter.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the SBTaskParameter. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The control system parameter unique identifier. Maximum length: 255
        /// </summary>
        public string? ParameterId { get; init; }

        /// <summary>
        /// The data type of the SBTaskParameter. Maximum length: 255
        /// </summary>
        public string? DataType { get; init; }

        /// <summary>
        /// The code which uniquely identifies the datatype in the control system. Maximum length: 255
        /// </summary>
        public string? DataTypeId { get; init; }

        /// <summary>
        /// Identifies how the control system uses the parameters. Possible values are: PO (Process Output),
        /// PI (Process Input), PP (Process Parameter). Maximum length: 255
        /// </summary>
        public string? UsageType { get; init; }

        /// <summary>
        /// If the UsageType property is set to PO or PI the added parameter indicates a material. This
        /// property is the Material name. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// The identifier assigned to the material by the control system. Maximum length: 255
        /// </summary>
        public string? MaterialCode { get; init; }

        /// <summary>
        /// The name of the unit of measure for the batch parameter. Maximum length: 255
        /// </summary>
        public string? UoMName { get; init; }

        /// <summary>
        /// The desired or target value for the parameter. Maximum length: 512
        /// </summary>
        public string? SetPoint { get; init; }

        /// <summary>
        /// The minimum value the parameter can assume. Maximum length: Max
        /// </summary>
        public string? LowerValue { get; init; }

        /// <summary>
        /// The maximum value the parameter can assume. Maximum length: Max
        /// </summary>
        public string? UpperValue { get; init; }

        /// <summary>
        /// The parameter value. Maximum length: 512
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// If TRUE, it is a Formula parameter; if FALSE it is a Master Recipe parameter.
        /// </summary>
        public bool? IsFormula { get; init; }
    }
}
