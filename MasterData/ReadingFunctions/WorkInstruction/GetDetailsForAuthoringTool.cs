using Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Gets the model design for the authoring tool
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetDetailsForAuthoringTool
    : ReadingFunctionBase<GetDetailsForAuthoringTool, GetDetailsForAuthoringTool.Request, GetDetailsForAuthoringTool.Response>
{
    private GetDetailsForAuthoringTool()
    {
    }

    /// <summary>
    /// Input parameters for GetDetailsForAuthoringTool.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Definition for which design has to be fetched.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Definition for which design has to be fetched.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// One record returned by GetDetailsForAuthoringTool.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The model design for the authoring tool. Maximum length: 2147483647
        /// </summary>
        public string? Model { get; init; }

        /// <summary>
        /// Natural key identifier of the Work Instruction Definition. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The Revision of the Work Instruction Definition. Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// The Parameters of the Work Instruction Definition.
        /// </summary>
        public List<WorkInstructionDefinitionParameterParameterType>? Parameters { get; init; }

        /// <summary>
        /// The UoMs of the Work Instruction Definition.
        /// </summary>
        public List<string>? UoMs { get; init; }

        /// <summary>
        /// Flag indicating whether the Work Instruction Definition is locked (True) or not (False).
        /// </summary>
        public bool? IsLocked { get; init; }
    }
}
