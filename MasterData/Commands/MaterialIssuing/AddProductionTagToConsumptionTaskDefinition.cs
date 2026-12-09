namespace Opcenter.Sdk.MasterData.Commands.MaterialIssuing;

/// <summary>
/// Adds a new Task Definition Parameter called ProductionTag to all Task Definitions of Task Type
/// ConsumptionTaskType, if it does not already exist. If the update of a matching Task Definition fails, the
/// error -11612 is returned. Otherwise, the Command returns an empty response.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class AddProductionTagToConsumptionTaskDefinition
    : AppCommandBase<AddProductionTagToConsumptionTaskDefinition, AddProductionTagToConsumptionTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddProductionTagToConsumptionTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddProductionTagToConsumptionTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// This parameter represents the value of the newly created task definition parameter. If left empty,
        /// the parameter will be created with empty value. Maximum length: 255
        /// </summary>
        public string? ProductionTag { get; init; }
    }
}
