using Opcenter.Sdk.MasterData.Entitys.Types.Foundation;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.Personnel;

/// <summary>
/// Retrieves list of SegregationTag available for a specific User.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class GetPersonSegregationTags
    : ReadingFunctionBase<GetPersonSegregationTags, GetPersonSegregationTags.Request, GetPersonSegregationTags.Response>
{
    private GetPersonSegregationTags()
    {
    }

    /// <summary>
    /// Input parameters for GetPersonSegregationTags.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// One record returned by GetPersonSegregationTags.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The Name of Segregation Tag. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The Description of Segregation Tag. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The Status of the Segregation Tag.
        /// </summary>
        public SegregationTagStatus? Status { get; init; }

        /// <summary>
        /// The Color of the Segregation Tag. Maximum length: 255
        /// </summary>
        public string? Color { get; init; }

        /// <summary>
        /// The Primary Key Identifier of the Segregation Tag.
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// A flag indicating if the Segregation Tag is selected.
        /// </summary>
        public bool? IsSelected { get; init; }
    }
}
