namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Logically deletes a parameter of a Work Master Header.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteWorkMasterHeaderParameter
    : AppCommandBase<DeleteWorkMasterHeaderParameter, DeleteWorkMasterHeaderParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkMasterHeaderParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkMasterHeaderParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the parameter to be deleted from the Work Master Header.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the parameter to be deleted from the Work Master Header.
        /// </summary>
        public Guid Id { get; }
    }
}
