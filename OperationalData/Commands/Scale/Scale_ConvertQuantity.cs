namespace Opcenter.Sdk.OperationalData.Commands.Scale;

/// <summary>
/// Converts a quantity from a source UoM to a target UoM.
/// </summary>
[OpcenterApp(OpcenterApps.Scale)]
public sealed class Scale_ConvertQuantity
    : AppCommandBase<Scale_ConvertQuantity, Scale_ConvertQuantity.Request, Scale_ConvertQuantity.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public Scale_ConvertQuantity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for Scale_ConvertQuantity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="quantity">
        /// -
        /// </param>
        /// <param name="sourceUoM">
        /// - Maximum length: 255
        /// </param>
        /// <param name="targetUoM">
        /// - Maximum length: 255
        /// </param>
        public Request(decimal quantity, string sourceUoM, string targetUoM)
        {
            ArgumentNullException.ThrowIfNull(sourceUoM);
            ArgumentNullException.ThrowIfNull(targetUoM);

            Quantity = quantity;
            SourceUoM = sourceUoM;
            TargetUoM = targetUoM;
        }

        /// <summary>
        /// -
        /// </summary>
        public decimal Quantity { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string SourceUoM { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string TargetUoM { get; }

        /// <summary>
        /// -
        /// </summary>
        public decimal? Density { get; init; }
    }

    /// <summary>
    /// The result returned by Scale_ConvertQuantity.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public decimal? ConvertedQuantity { get; init; }
    }
}
