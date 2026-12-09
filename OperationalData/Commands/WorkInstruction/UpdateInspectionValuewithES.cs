namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Updates the Inspection Value.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateInspectionValuewithES
    : AppCommandBase<UpdateInspectionValuewithES, UpdateInspectionValuewithES.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateInspectionValuewithES(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateInspectionValuewithES.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The Opcenter Id input field.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The Opcenter Id input field.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Opcenter MeasuredAttributeValue input field.
        /// </summary>
        public bool? MeasuredAttributeValue { get; init; }

        /// <summary>
        /// The Opcenter MeasuredVariableValue input field.
        /// </summary>
        public decimal? MeasuredVariableValue { get; init; }

        /// <summary>
        /// The Opcenter FailureId input field.
        /// </summary>
        public Guid? FailureId { get; init; }
    }
}
