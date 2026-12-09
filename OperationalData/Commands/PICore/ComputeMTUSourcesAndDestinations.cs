using Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Joins the lists returned by ComputeMTUDestinations and ComputeMTUSources.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class ComputeMTUSourcesAndDestinations
    : AppCommandBase<ComputeMTUSourcesAndDestinations, ComputeMTUSourcesAndDestinations.Request, ComputeMTUSourcesAndDestinations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ComputeMTUSourcesAndDestinations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ComputeMTUSourcesAndDestinations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mTUId">
        /// The identifier of MTU.
        /// </param>
        public Request(Guid mTUId)
        {
            MTUId = mTUId;
        }

        /// <summary>
        /// The identifier of MTU.
        /// </summary>
        public Guid MTUId { get; }

        /// <summary>
        /// The maximum path lenght that must be explored in order to detect all the manufacturing operations
        /// that have received a contribution from and have given a contribution to the given MTU.
        /// </summary>
        public int? Distance { get; init; }

        /// <summary>
        /// Starting date of the time range filtering the retrieval of MTU Sources and Destination (expressed
        /// in UTC format).
        /// </summary>
        public DateTimeOffset? FromDate { get; init; }

        /// <summary>
        /// Ending date of the time range filtering the retrieval of MTU Destination and Sources (expressed in
        /// UTC format).
        /// </summary>
        public DateTimeOffset? ToDate { get; init; }

        /// <summary>
        /// Reference quantity (of material) that can be used to calculate which percentage of the material,
        /// contained in the source MTU, has been used to perform the manufacturing operations leading to the
        /// material quantity of the given MTU and which percentage of the material, contained in the given
        /// MTU, is used to perform the manufacturing operation leading to each MTU destination.
        /// </summary>
        public decimal? ReferenceQuantity { get; init; }

        /// <summary>
        /// The Unit of Measure of the reference quantity.
        /// </summary>
        public string? ReferenceUoMNId { get; init; }

        /// <summary>
        /// Set a list of manufacturing operation types to be excluded from the exploration.
        /// </summary>
        public List<string>? ExcludedOperationTypes { get; init; }

        /// <summary>
        /// TRUE if you want to include in the calculation all the manufacturing operations that do not change
        /// the MTU NId; FALSE otherwise.
        /// </summary>
        public bool? IncludeOperationsWhereSourceMTUEqualsToDestinationMTU { get; init; }

        /// <summary>
        /// TRUE to collapse all the parallel edges into a single edge. FALSE otherwise. Two edges are defined
        /// parallel when sharing the same vertices.
        /// </summary>
        public bool? CollapseParallelEdges { get; init; }
    }

    /// <summary>
    /// The result returned by ComputeMTUSourcesAndDestinations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of MTUs which have either given or received a material contribution.
        /// </summary>
        public List<GraphNode>? Nodes { get; init; }

        /// <summary>
        /// The list of material contributions, in terms of material quantity.
        /// </summary>
        public List<GraphEdge>? Edges { get; init; }
    }
}
