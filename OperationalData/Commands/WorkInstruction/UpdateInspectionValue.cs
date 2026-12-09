namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Updates the value of an inspection value.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateInspectionValue
    : AppCommandBase<UpdateInspectionValue, UpdateInspectionValue.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateInspectionValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateInspectionValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the inspection value to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the inspection value to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The measured attribute value.
        /// </summary>
        public bool? MeasuredAttributeValue { get; init; }

        /// <summary>
        /// The measured variable value.
        /// </summary>
        public decimal? MeasuredVariableValue { get; init; }

        /// <summary>
        /// Natural identifier of the failure to be associated.
        /// </summary>
        public Guid? FailureId { get; init; }
    }
}
