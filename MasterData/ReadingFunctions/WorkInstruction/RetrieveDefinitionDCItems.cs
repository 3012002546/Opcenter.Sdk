using Opcenter.Sdk.MasterData.Entitys.Types.WorkInstruction.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Retrieves the values of Section NId, Step NId, and Step Item NId for the given Work Instruction
/// Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class RetrieveDefinitionDCItems
    : ReadingFunctionBase<RetrieveDefinitionDCItems, RetrieveDefinitionDCItems.Request, RetrieveDefinitionDCItems.Response>
{
    private RetrieveDefinitionDCItems()
    {
    }

    /// <summary>
    /// Input parameters for RetrieveDefinitionDCItems.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Definition.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// One record returned by RetrieveDefinitionDCItems.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// Represents the Section NId, Step NId, and Step Item NId of the Work Instruction Definition.
        /// </summary>
        public List<WorkInstructionDefinitionContentType> WorkInstructionDefinitionContent { get; init; } = null!;
    }
}
