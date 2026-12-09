using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Updates an automation parameter of an Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class UpdateAutomationNodeInstanceParameter
    : AppCommandBase<UpdateAutomationNodeInstanceParameter, UpdateAutomationNodeInstanceParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateAutomationNodeInstanceParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateAutomationNodeInstanceParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Automation Node Instance Parameter to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Automation Node Instance Parameter to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Tha tag information for the Automation Node.
        /// </summary>
        public TagAspectParameterType? TagAspect { get; init; }

        /// <summary>
        /// The string representing the value of the Automation Node Type Parameter in case of Data Type
        /// Scalar. Maximum length: 255
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// The values of the Automation Node Instance Parameter in case of Data Type Array.
        /// </summary>
        public List<string>? ParameterValues { get; init; }
    }
}
