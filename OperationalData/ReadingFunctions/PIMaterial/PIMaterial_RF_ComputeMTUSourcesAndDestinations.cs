using Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PIMaterial;

/// <summary>
/// Lists the MTUs that have received a contribution, in terms of material quantity, from the MTU passed as
/// input and the MTUs that have contributed to the realization of the MTU passed as input.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_RF_ComputeMTUSourcesAndDestinations
    : ReadingFunctionBase<PIMaterial_RF_ComputeMTUSourcesAndDestinations, PIMaterial_RF_ComputeMTUSourcesAndDestinations.Request, PIMaterial_RF_ComputeMTUSourcesAndDestinations.Response>
{
    private PIMaterial_RF_ComputeMTUSourcesAndDestinations()
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_RF_ComputeMTUSourcesAndDestinations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the MTU. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the MTU. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The maximum path lenght that must be explored in order to detect all the manufacturing operations
        /// that have received a contribution from and have given a contribution to the given MTU.
        /// </summary>
        public int? Distance { get; init; }

        /// <summary>
        /// Starting date of the time range filtering the retrieval of MTU Sources and Destinations (expressed
        /// in UTC format).
        /// </summary>
        public DateTimeOffset? FromDate { get; init; }

        /// <summary>
        /// Ending date of the time range filtering the retrieval of MTU Destinations and Sources (expressed
        /// in UTC format).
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
        /// The Unit of Measure of the reference quantity. Maximum length: 255
        /// </summary>
        public string? ReferenceUoMNId { get; init; }

        /// <summary>
        /// Set the list of manufacturing operation types that must be excluded from the exploration.
        /// </summary>
        public List<string>? ExcludedOperationTypes { get; init; }

        /// <summary>
        /// TRUE if you want to include in the calculation all the manufacturing operations that do not change
        /// the MTU NId; FALSE otherwise.
        /// </summary>
        public bool? IncludeOperationsWhereSourceMTUEqualsToDestinationMTU { get; init; }

        /// <summary>
        /// TRUE to collapse all the parallel edges into a single edge; FALSE otherwise. Two edges are defined
        /// parallel when sharing the same vertices.
        /// </summary>
        public bool? CollapseParallelEdges { get; init; }
    }

    /// <summary>
    /// One record returned by PIMaterial_RF_ComputeMTUSourcesAndDestinations.
    /// </summary>
    public sealed class Response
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
