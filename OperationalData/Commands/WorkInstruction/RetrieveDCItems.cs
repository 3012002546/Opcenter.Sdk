using Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Retrieve the values of Section NId, Step NId, Step Item Id, and Step Item NId for the given Work
/// Instruction.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class RetrieveDCItems
    : AppCommandBase<RetrieveDCItems, RetrieveDCItems.Request, RetrieveDCItems.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RetrieveDCItems(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RetrieveDCItems.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by RetrieveDCItems.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Represents the list of the Section NId, Step NId, Id and NId of the Work Instruction Step Item.
        /// </summary>
        public List<WorkInstructionContentType>? WorkInstructionContent { get; init; }
    }
}
