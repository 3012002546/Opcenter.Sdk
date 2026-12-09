using Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates the Equipment for a Parameter Requirement of a Work Order Operation. The command returns the
/// respective error code by performing the following checks: 10968: checks if the Equipment being associated
/// with Parameter Requirement is a valid Equipment. 10969: checks if parameters already exist with same
/// Equipment association or without any association before saving the Equipment modifications.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkOrderOperationParameterRequirement
    : AppCommandBase<UpdateWorkOrderOperationParameterRequirement, UpdateWorkOrderOperationParameterRequirement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkOrderOperationParameterRequirement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkOrderOperationParameterRequirement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="parameters">
        /// List of parameters stored in the Type: UpdateProcessParameterType
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts.UpdateProcessParameterType> parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);

            Parameters = parameters;
        }

        /// <summary>
        /// List of parameters stored in the Type: UpdateProcessParameterType
        /// </summary>
        public List<UpdateProcessParameterType> Parameters { get; }
    }
}
