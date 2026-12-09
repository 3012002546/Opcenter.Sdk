namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates an Inspection Operation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateInspectionOperation
    : AppCommandBase<UpdateInspectionOperation, UpdateInspectionOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateInspectionOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateInspectionOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// Identifier of the Inspection Operation to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// Identifier of the Inspection Operation to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Name of the Inspection Operation. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Inspection Operation. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }
}
