namespace Opcenter.Sdk.MasterData.Commands.MaterialIssuing;

/// <summary>
/// Add the Reason Code parameter to TaskDefinitionParameter to all consumption TaskDefinition if they don't
/// already have one. ReasonCode the value of the reason code. It's optional. Errors -11612: The Consumption
/// Task Definition (NId: %NId%, Revision: %Revision%) was not updated: error %Error%. Returns empty response.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class AddReasonCodeToConsumptionTaskDefinition
    : AppCommandBase<AddReasonCodeToConsumptionTaskDefinition, AddReasonCodeToConsumptionTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddReasonCodeToConsumptionTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddReasonCodeToConsumptionTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The value of the Reason Code you want to associate to the Consumption Task Definition. Maximum
        /// length: 255
        /// </summary>
        public string? ReasonCode { get; init; }
    }
}
