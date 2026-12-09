namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates the properties of Bill of Quality.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateBillOfQuality
    : AppCommandBase<UpdateBillOfQuality, UpdateBillOfQuality.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBillOfQuality(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBillOfQuality.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// ID of BillOfQuality.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// ID of BillOfQuality.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Name of BillOfQuality. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of BillOfQuality. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }
}
