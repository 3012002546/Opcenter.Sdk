namespace Opcenter.Sdk.MasterData.Commands.EquipmentLabeling;

/// <summary>
/// Updates the Printer property of a piece of Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentLabeling)]
public sealed class EquipmentLabeling_UpdateEquipmentConfigLabeling
    : AppCommandBase<EquipmentLabeling_UpdateEquipmentConfigLabeling, EquipmentLabeling_UpdateEquipmentConfigLabeling.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentLabeling_UpdateEquipmentConfigLabeling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentLabeling_UpdateEquipmentConfigLabeling.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the piece of Equimpment, whose Printer property must be updated.
        /// Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the piece of Equimpment, whose Printer property must be updated.
        /// Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the printer. Also a natural key identifier. Maximum length: 255
        /// </summary>
        public string? Printer { get; init; }

        /// <summary>
        /// The natural key identifier of the Label Template used for Equipment Label Printing. Maximum
        /// length: 255
        /// </summary>
        public string? LabelTemplateNId { get; init; }
    }
}
