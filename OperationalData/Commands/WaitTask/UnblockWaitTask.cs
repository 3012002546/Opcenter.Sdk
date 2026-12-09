using Opcenter.Sdk.OperationalData.Entitys.Types.WaitTask_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WaitTask;

/// <summary>
/// This command is intended for a generic business purpose and so, can be used in a custom signal. The input
/// properties of the command can hold upto 5 input values and 5 output values. Each input property is a (key,
/// value) pair, where Key is String and Value can be String / Decimal / Boolean. -the input properties,
/// InputUnblockWaitTask, are intended for unblocking a Wait Task by matching the (key, value) of input
/// properties with (key, value) of input parameters of the Wait Task. -the input properties,
/// OutputUnblockWaitTask, are intended for setting as output parameters of the Wait Task. You can configure
/// the command in a signal, and transform each input property to receive a (key, value). You may configure as
/// many input properties as required (maximum 5 for each input and output). The command performs the
/// following check and returns a warning accordingly: 18960: checks if the parameter contains a value.
/// </summary>
[OpcenterApp(OpcenterApps.WaitTask)]
public sealed class UnblockWaitTask
    : AppCommandBase<UnblockWaitTask, UnblockWaitTask.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnblockWaitTask(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnblockWaitTask.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="inputUnblockWaitTask_1">
        /// An input property (key, value) intended for unblocking a Wait Task by matching its (key, value)
        /// with (key, value) of input parameters of the Wait Task.
        /// </param>
        public Request(
            Opcenter.Sdk.OperationalData.Entitys.Types.WaitTask_OP.Contracts.UnblockWaitTaskParameter inputUnblockWaitTask_1)
        {
            ArgumentNullException.ThrowIfNull(inputUnblockWaitTask_1);

            InputUnblockWaitTask_1 = inputUnblockWaitTask_1;
        }

        /// <summary>
        /// An input property (key, value) intended for unblocking a Wait Task by matching its (key, value)
        /// with (key, value) of input parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter InputUnblockWaitTask_1 { get; }

        /// <summary>
        /// An input property (key, value) intended for unblocking a Wait Task by matching its (key, value)
        /// with (key, value) of input parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? InputUnblockWaitTask_2 { get; init; }

        /// <summary>
        /// An input property (key, value) intended for unblocking a Wait Task by matching its (key, value)
        /// with (key, value) of input parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? InputUnblockWaitTask_3 { get; init; }

        /// <summary>
        /// An input property (key, value) intended for unblocking a Wait Task by matching its (key, value)
        /// with (key, value) of input parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? InputUnblockWaitTask_4 { get; init; }

        /// <summary>
        /// An input property (key, value) intended for unblocking a Wait Task by matching its (key, value)
        /// with (key, value) of input parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? InputUnblockWaitTask_5 { get; init; }

        /// <summary>
        /// An input property (key, value) intended for passing to output parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? OutPutUnblockWaitTask_1 { get; init; }

        /// <summary>
        /// An input property (key, value) intended for passing to output parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? OutPutUnblockWaitTask_2 { get; init; }

        /// <summary>
        /// An input property (key, value) intended for passing to output parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? OutPutUnblockWaitTask_3 { get; init; }

        /// <summary>
        /// An input property (key, value) intended for passing to output parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? OutPutUnblockWaitTask_4 { get; init; }

        /// <summary>
        /// An input property (key, value) intended for passing to output parameters of the Wait Task.
        /// </summary>
        public UnblockWaitTaskParameter? OutPutUnblockWaitTask_5 { get; init; }
    }
}
