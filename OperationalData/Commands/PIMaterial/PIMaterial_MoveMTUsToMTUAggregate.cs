using Opcenter.Sdk.OperationalData.Entitys.Types.PIMaterial_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Moves one or more Material Tracking Units to a Material Tracking Unit Aggregate.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_MoveMTUsToMTUAggregate
    : AppCommandBase<PIMaterial_MoveMTUsToMTUAggregate, PIMaterial_MoveMTUsToMTUAggregate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_MoveMTUsToMTUAggregate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_MoveMTUsToMTUAggregate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialTrackingUnitAggregateNId">
        /// The natural identifier of the MTU Aggregate. Maximum length: 255
        /// </param>
        /// <param name="materialTrackingUnitNIdsWithSequence">
        /// List of MTU natural identifiers, and sequences of Material Requirements to which they are
        /// associated to.
        /// </param>
        public Request(
            string materialTrackingUnitAggregateNId,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.PIMaterial_OP.Contracts.RequirementMTUWithSequence> materialTrackingUnitNIdsWithSequence)
        {
            ArgumentNullException.ThrowIfNull(materialTrackingUnitAggregateNId);
            ArgumentNullException.ThrowIfNull(materialTrackingUnitNIdsWithSequence);

            MaterialTrackingUnitAggregateNId = materialTrackingUnitAggregateNId;
            MaterialTrackingUnitNIdsWithSequence = materialTrackingUnitNIdsWithSequence;
        }

        /// <summary>
        /// The natural identifier of the MTU Aggregate. Maximum length: 255
        /// </summary>
        public string MaterialTrackingUnitAggregateNId { get; }

        /// <summary>
        /// List of MTU natural identifiers, and sequences of Material Requirements to which they are
        /// associated to.
        /// </summary>
        public List<RequirementMTUWithSequence> MaterialTrackingUnitNIdsWithSequence { get; }

        /// <summary>
        /// Optional fields used to enrich the provided information about the Functional Transaction when
        /// firing the MTUOperationCompleted Event.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? CustomFields { get; init; }
    }
}
