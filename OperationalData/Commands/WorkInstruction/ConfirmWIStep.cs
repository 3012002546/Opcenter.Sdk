using Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Confirms form submission of the data collection Work Instruction Step along with validation for the
/// entered values.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class ConfirmWIStep
    : AppCommandBase<ConfirmWIStep, ConfirmWIStep.Request, ConfirmWIStep.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ConfirmWIStep(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ConfirmWIStep.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The Opcenter Id input field.
        /// </param>
        /// <param name="items">
        /// The Opcenter Items input field.
        /// </param>
        public Request(
            Guid id,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts.DataCollectionStepItem> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            Id = id;
            Items = items;
        }

        /// <summary>
        /// The Opcenter Id input field.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Opcenter Items input field.
        /// </summary>
        public List<DataCollectionStepItem> Items { get; }
    }

    /// <summary>
    /// The result returned by ConfirmWIStep.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter ExecutionDate output field.
        /// </summary>
        public DateTimeOffset? ExecutionDate { get; init; }

        /// <summary>
        /// The Opcenter ItemValueOutOfSpecificationMessages output field.
        /// </summary>
        public List<string>? ItemValueOutOfSpecificationMessages { get; init; }
    }
}
