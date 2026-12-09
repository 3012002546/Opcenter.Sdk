using Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Updates an existing Hazard And Safety Pictogram.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class UpdateHazardAndSafetyPictogram
    : AppCommandBase<UpdateHazardAndSafetyPictogram, UpdateHazardAndSafetyPictogram.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateHazardAndSafetyPictogram(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateHazardAndSafetyPictogram.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Hazard And Safety Pictogram to be updated.
        /// </param>
        /// <param name="type">
        /// The type of the Hazard And Safety Pictogram to be updated.
        /// </param>
        public Request(Guid id, global::Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts.PictogramTypes type)
        {
            Id = id;
            Type = type;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Pictogram to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Hazard And Safety Pictogram to be updated. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The path leading to the picture describing the Hazard And Safety Pictogram to be updated.
        /// </summary>
        public FileTypeParam? Icon { get; init; }

        /// <summary>
        /// The type of the Hazard And Safety Pictogram to be updated.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts.PictogramTypes Type { get; }

        /// <summary>
        /// The additional information about the Hazard And Safety Pictogram to be updated. Maximum length:
        /// 255
        /// </summary>
        public string? Description { get; init; }
    }
}
