using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Updates an existing Process Definition Parameter.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class UpdateProcessDefinitionParameter
    : AppCommandBase<UpdateProcessDefinitionParameter, UpdateProcessDefinitionParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateProcessDefinitionParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateProcessDefinitionParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition Parameter to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition Parameter to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of the Process Definition Parameter. Maximum length: 512
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// The type of the Process Definition Parameter.
        /// </summary>
        public SupportedTypes? ParameterType { get; init; }

        /// <summary>
        /// Indicates if the parameter is one of the following: 0 = input/output, 1 = input, 2 = output
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.TSK_MS.Contracts.TaskDefinitionParameterDirections? Direction { get; init; }

        /// <summary>
        /// Defines if at runtime the value of the parameter can be modified or not.
        /// </summary>
        public bool? IsReadOnly { get; init; }

        /// <summary>
        /// The UoM of the parameter when it represents a quantity. Maximum length: 255
        /// </summary>
        public string? ParameterUoMNId { get; init; }
    }
}
