namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Updates an automation parameter of an Automation Node Type.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class UpdateAutomationNodeTypeParameter
    : AppCommandBase<UpdateAutomationNodeTypeParameter, UpdateAutomationNodeTypeParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateAutomationNodeTypeParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateAutomationNodeTypeParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Type Parameter to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Type Parameter to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The string representing the value of the Automation Node Type Parameter in case of Data Type
        /// Scalar. Maximum length: 255
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// If set to True, the Automation Parameter will not be connected to the field devices and it cannot
        /// be modified from the Automation Gateway Server and will assume the value specified in the Default
        /// Value field as a constant.
        /// </summary>
        public bool? IsStatic { get; init; }

        /// <summary>
        /// If set to True, it indicates that the value of the Automation Parameter is restored to its value
        /// directly prior to the restart of the automation system, for example due to a failure.
        /// </summary>
        public bool? IsPersistent { get; init; }

        /// <summary>
        /// If set to True, it indicates that the Automation Parameter will not be connected to the field
        /// devices but can be modified by means of the writing function on the Automation Gateway Server.
        /// </summary>
        public bool? IsInternal { get; init; }

        /// <summary>
        /// The values of the Automation Node Instance Parameter in case of Data Type Array.
        /// </summary>
        public List<string>? ParameterValues { get; init; }
    }
}
