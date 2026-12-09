namespace Opcenter.Sdk.MasterData.ReadingFunctions.Personnel;

/// <summary>
/// Retrieves the image related to the person as base64 string.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class GetPersonImage
    : ReadingFunctionBase<GetPersonImage, GetPersonImage.Request, GetPersonImage.Response>
{
    private GetPersonImage()
    {
    }

    /// <summary>
    /// Input parameters for GetPersonImage.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="imageId">
        /// The Primary Key Identifier of the Image to be retrieved. Maximum length: 255
        /// </param>
        public Request(string imageId)
        {
            ArgumentNullException.ThrowIfNull(imageId);

            ImageId = imageId;
        }

        /// <summary>
        /// The Primary Key Identifier of the Image to be retrieved. Maximum length: 255
        /// </summary>
        public string ImageId { get; }
    }

    /// <summary>
    /// One record returned by GetPersonImage.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The Url of the retrieved Image. Maximum length: 255
        /// </summary>
        public string? ImageUrl { get; init; }
    }
}
