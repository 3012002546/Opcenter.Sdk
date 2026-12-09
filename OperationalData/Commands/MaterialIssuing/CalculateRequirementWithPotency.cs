using Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Calculates the current remaining quantity to sastisfy the Material Requirement according to the Material
/// Potency. The command does not return any errors.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class CalculateRequirementWithPotency
    : AppCommandBase<CalculateRequirementWithPotency, CalculateRequirementWithPotency.Request, CalculateRequirementWithPotency.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CalculateRequirementWithPotency(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CalculateRequirementWithPotency.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="currentQuantity">
        /// The quantity of Material currently loaded to satisfy the Material Requirement.
        /// </param>
        /// <param name="requiredQuantity">
        /// The Material quantity required to satisfy the Material Requirement.
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing_OP.Contracts.QuantityWithLotPotency> currentQuantity,
            decimal requiredQuantity)
        {
            ArgumentNullException.ThrowIfNull(currentQuantity);

            CurrentQuantity = currentQuantity;
            RequiredQuantity = requiredQuantity;
        }

        /// <summary>
        /// The quantity of Material currently loaded to satisfy the Material Requirement.
        /// </summary>
        public List<QuantityWithLotPotency> CurrentQuantity { get; }

        /// <summary>
        /// The Material quantity required to satisfy the Material Requirement.
        /// </summary>
        public decimal RequiredQuantity { get; }

        /// <summary>
        /// The Potency of the Material.
        /// </summary>
        public decimal? MaterialPotency { get; init; }

        /// <summary>
        /// The Potency of the Lot.
        /// </summary>
        public decimal? LotPotency { get; init; }

        /// <summary>
        /// The Unit of Measure used to express the quantities. Maximum length: 255
        /// </summary>
        public string? UoMNId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public decimal? Density { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? InputUoM { get; init; }
    }

    /// <summary>
    /// The result returned by CalculateRequirementWithPotency.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The quantity of Material calculated according to the Material Potency.
        /// </summary>
        public decimal? CurrentQuantity { get; init; }

        /// <summary>
        /// The quantity of Material still required to satisfy the Material Requirement.
        /// </summary>
        public decimal? RemainingQuantity { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public decimal? RemainingQuantityWithInputUoM { get; init; }
    }
}
