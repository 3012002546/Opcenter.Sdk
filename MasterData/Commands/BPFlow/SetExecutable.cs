using Opcenter.Sdk.MasterData.Entitys.Types.BPF_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Performs the consistency check on the Process Definition model. The XML schema is validated as well as
/// several executability restraints. If no error is returned, the IsExecutable flag is set to true, otherwise
/// a list of messages is returned.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class SetExecutable
    : AppCommandBase<SetExecutable, SetExecutable.Request, SetExecutable.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetExecutable(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetExecutable.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by SetExecutable.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of errors and warnings encountered during the consistency check.
        /// </summary>
        public List<CheckResultParameterType>? Message { get; init; }
    }
}
