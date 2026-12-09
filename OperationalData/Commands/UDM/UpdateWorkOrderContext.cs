namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Updates one or more properties of a Work Order Context.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UpdateWorkOrderContext
    : AppCommandBase<UpdateWorkOrderContext, UpdateWorkOrderContext.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderContext(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderContext.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Context to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Context to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Work Order related to the Work Order Context. Maximum length:
        /// 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order Operation related to the Work Order Context. Maximum
        /// length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }
    }
}
