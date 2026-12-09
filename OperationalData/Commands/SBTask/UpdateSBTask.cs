using Opcenter.Sdk.OperationalData.Entitys.Types.CT_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SBTask;

/// <summary>
/// Given the Guid of the SBTask, modifies the value of one or more of its parameters.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class UpdateSBTask
    : AppCommandBase<UpdateSBTask, UpdateSBTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSBTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSBTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskId">
        /// The identifier of the SBTask.
        /// </param>
        public Request(Guid taskId)
        {
            TaskId = taskId;
        }

        /// <summary>
        /// The identifier of the SBTask.
        /// </summary>
        public Guid TaskId { get; }

        /// <summary>
        /// The name of the SBTask. The string's length must not exceed the maximum length of 32 characters.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the SBTask. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The identifier of the order fulfilled by the batch. The string's length must not exceed the
        /// maximum length of 32 characters. Maximum length: 255
        /// </summary>
        public string? OrderId { get; init; }

        /// <summary>
        /// The order classification on SIMATIC BATCH. The string's length must not exceed the maximum length
        /// of 32 characters. Maximum length: 255
        /// </summary>
        public string? OrderCategory { get; init; }

        /// <summary>
        /// If it set to TRUE, when a SBTask is created, the associated batch on SIMATIC BATCH is
        /// automatically started; otherwise, the batch on SIMATIC BATCH must be manually started.
        /// </summary>
        public bool? AutoStart { get; init; }

        /// <summary>
        /// The name of the formula. Maximum length: 255
        /// </summary>
        public string? FormulaName { get; init; }

        /// <summary>
        /// The version of the formula. Maximum length: 255
        /// </summary>
        public string? FormulaVersion { get; init; }

        /// <summary>
        /// The default quantity the underlying batch will be executed with. The default value is 0.
        /// </summary>
        public decimal? Quantity { get; init; }

        /// <summary>
        /// The list of the parameters of the SBTask.
        /// </summary>
        public List<ControlTaskParameterSet>? Parameters { get; init; }

        /// <summary>
        /// If TRUE, SIMATIC BATCH automatically creates a batch associated to the SBTask; if FALSE no batch
        /// is automatically created.
        /// </summary>
        public bool? AutomaticBatchCreation { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The name of the Batch Maximum length: 255
        /// </summary>
        public string? BatchName { get; init; }

        /// <summary>
        /// This property specifies the start mode for the batch. Possibile values are: Operation (Manual
        /// Start) Immediate (Immediate Start) Maximum length: Max
        /// </summary>
        public string? BatchStartMode { get; init; }
    }
}
