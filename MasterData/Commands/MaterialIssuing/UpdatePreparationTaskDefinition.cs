namespace Opcenter.Sdk.MasterData.Commands.MaterialIssuing;

/// <summary>
/// Updates the Preparation Task Definition name or description. If the Name and/or Description input
/// parameters are null or empty then the current values are not changed. If input Name and Description input
/// parameters, are not empty, the command first deletes the current property values and then set the new
/// values. The command may return the following errors: Error -11612: The Preparation Task Definition,
/// identified by its NId and Revision, could not be updated. Error -11613: The Preparation Task Definition
/// current property values could not be deleted. Error -11614: The Preparation Task Definition, identified by
/// its Id, was not found.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class UpdatePreparationTaskDefinition
    : AppCommandBase<UpdatePreparationTaskDefinition, UpdatePreparationTaskDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdatePreparationTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdatePreparationTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Consumption Task Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Consumption Task Definition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Consumption Task Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Consumption Task Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
