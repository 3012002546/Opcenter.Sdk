using Opcenter.Sdk.MasterData.Entitys.Types.AGW_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Sends the modified values of the Automation Node Paramenter to the Automation Gateway Server.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class WriteAutomationNodeParameters
    : AppCommandBase<WriteAutomationNodeParameters, WriteAutomationNodeParameters.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WriteAutomationNodeParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WriteAutomationNodeParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="automationNodeName">
        /// The Opcenter AutomationNodeName input field. Maximum length: 255.
        /// </param>
        /// <param name="modifiedAutomationNodeParameters">
        /// The Opcenter ModifiedAutomationNodeParameters input field.
        /// </param>
        public Request(
            string automationNodeName,
            List<Opcenter.Sdk.MasterData.Entitys.Types.AGW_MS.Contracts.ModifiedAutomationNodeParameterParameterType> modifiedAutomationNodeParameters)
        {
            ArgumentNullException.ThrowIfNull(automationNodeName);
            ArgumentNullException.ThrowIfNull(modifiedAutomationNodeParameters);

            AutomationNodeName = automationNodeName;
            ModifiedAutomationNodeParameters = modifiedAutomationNodeParameters;
        }

        /// <summary>
        /// The Opcenter AutomationNodeName input field. Maximum length: 255.
        /// </summary>
        public string AutomationNodeName { get; }

        /// <summary>
        /// The Opcenter ModifiedAutomationNodeParameters input field.
        /// </summary>
        public List<ModifiedAutomationNodeParameterParameterType> ModifiedAutomationNodeParameters { get; }
    }
}
