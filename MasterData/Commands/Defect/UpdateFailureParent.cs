namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Update the associated parent. If ParentFailureId is null, the failure is promoted as root.
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class UpdateFailureParent
    : AppCommandBase<UpdateFailureParent, UpdateFailureParent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateFailureParent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateFailureParent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// -
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? FailureParentId { get; init; }
    }
}
