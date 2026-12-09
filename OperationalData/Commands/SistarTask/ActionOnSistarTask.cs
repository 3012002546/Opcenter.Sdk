using Opcenter.Sdk.OperationalData.Entitys.Types.TSK_OP.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Manages the ActionOnTaskRequested event called upon a Sistar Task. The command checks if the transition is
/// managed, if not error 13003 is returned. If the transition yelds to an empty Batch status, the command
/// calls the CreateBatch command of SistarDriver Functional Block; otherwise ChangeBatchStatus command is
/// called instead. If the Batch status is not recognized by the system, error -13010 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class ActionOnSistarTask
    : AppCommandBase<ActionOnSistarTask, ActionOnSistarTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ActionOnSistarTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ActionOnSistarTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="actionInfo">
        /// Details about the action called upon the Task.
        /// </param>
        /// <param name="statusInfo">
        /// Details about the current and previous status of the Task.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.TSK_OP.Contracts.TaskActionEventArgs actionInfo,
            Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts.StatusEventArgs statusInfo)
        {
            ArgumentNullException.ThrowIfNull(actionInfo);
            ArgumentNullException.ThrowIfNull(statusInfo);

            ActionInfo = actionInfo;
            StatusInfo = statusInfo;
        }

        /// <summary>
        /// Details about the action called upon the Task.
        /// </summary>
        public TaskActionEventArgs ActionInfo { get; }

        /// <summary>
        /// Details about the current and previous status of the Task.
        /// </summary>
        public StatusEventArgs StatusInfo { get; }
    }
}
