using Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Creates a Hazard And Safety Pictogram.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class CreateHazardAndSafetyPictogram
    : AppCommandBase<CreateHazardAndSafetyPictogram, CreateHazardAndSafetyPictogram.Request, CreateHazardAndSafetyPictogram.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateHazardAndSafetyPictogram(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateHazardAndSafetyPictogram.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Hazard And Safety Pictogram. Maximum length: 255
        /// </param>
        /// <param name="icon">
        /// The path leading to the picture describing the Hazard And Safety Pictogram.
        /// </param>
        /// <param name="type">
        /// The type of the Hazard And Safety Pictogram.
        /// </param>
        public Request(
            string nId,
            Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts.FileTypeParam icon,
            Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts.PictogramTypes type)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(icon);

            NId = nId;
            Icon = icon;
            Type = type;
        }

        /// <summary>
        /// The natural identifier of the Hazard And Safety Pictogram. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the Hazard And Safety Pictogram. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The path leading to the picture describing the Hazard And Safety Pictogram.
        /// </summary>
        public FileTypeParam Icon { get; }

        /// <summary>
        /// The type of the Hazard And Safety Pictogram.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.HNS_MS.Contracts.PictogramTypes Type { get; }

        /// <summary>
        /// The additional information about the Hazard And Safety Pictogram. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateHazardAndSafetyPictogram.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the newly created HazardAndSafetyPictogram.
        /// </summary>
        public Guid? HazardAndSafetyPictogramId { get; init; }
    }
}
