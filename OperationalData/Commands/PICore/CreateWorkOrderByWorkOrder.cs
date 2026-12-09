namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates a new Work Order as copy of an an existing Work Order. The command may return the following error
/// codes, during its execution:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateWorkOrderByWorkOrder
    : AppCommandBase<CreateWorkOrderByWorkOrder, CreateWorkOrderByWorkOrder.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkOrderByWorkOrder(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkOrderByWorkOrder.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Work Order that will be created. Maximum length: 255
        /// </param>
        /// <param name="sourceWorkOrderNId">
        /// The natural identifier of the Work Order of which the new Work Order will be a copy. Maximum
        /// length: 255
        /// </param>
        public Request(string nId, string sourceWorkOrderNId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(sourceWorkOrderNId);

            NId = nId;
            SourceWorkOrderNId = sourceWorkOrderNId;
        }

        /// <summary>
        /// The natural identifier of the Work Order that will be created. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The natural identifier of the Work Order of which the new Work Order will be a copy. Maximum
        /// length: 255
        /// </summary>
        public string SourceWorkOrderNId { get; }
    }
}
