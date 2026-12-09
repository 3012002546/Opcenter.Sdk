using Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Confirms form submission of the data collection Work Instruction Step along with validation for the
/// entered values.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class ConfirmDataCollectionStep
    : AppCommandBase<ConfirmDataCollectionStep, ConfirmDataCollectionStep.Request, ConfirmDataCollectionStep.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ConfirmDataCollectionStep(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ConfirmDataCollectionStep.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The natural key identifier of the Work Instruction Step to be confirmed.
        /// </param>
        /// <param name="items">
        /// List of the Work Instruction Step Items containing their natural identifiers along with their
        /// values.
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
        /// The Opcenter IdFlag0 input field.
        /// </summary>
        public bool? IdFlag0 { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Instruction Step to be confirmed.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// List of the Work Instruction Step Items containing their natural identifiers along with their
        /// values.
        /// </summary>
        public List<DataCollectionStepItem> Items { get; }
    }

    /// <summary>
    /// The result returned by ConfirmDataCollectionStep.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Indicates the date and time of confirmation by the user.
        /// </summary>
        public DateTimeOffset? ExecutionDate { get; init; }

        /// <summary>
        /// Information of the items voilating the limits.
        /// </summary>
        public List<string>? ItemValueOutOfSpecificationMessages { get; init; }
    }
}
