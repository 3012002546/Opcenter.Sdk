using Opcenter.Sdk.MasterData.Entitys.Types.CT_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Creates a new SBTaskDefinition together with its set of parameters.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class CreateSBTaskDefinitionWithParameters
    : AppCommandBase<CreateSBTaskDefinitionWithParameters, CreateSBTaskDefinitionWithParameters.Request, CreateSBTaskDefinitionWithParameters.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateSBTaskDefinitionWithParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateSBTaskDefinitionWithParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the SBTaskDefinition. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the SBTaskDefinition. Maximum length: 128.
        /// </param>
        /// <param name="masterRecipeName">
        /// The name of the Master Recipe. Maximum length: 255
        /// </param>
        /// <param name="masterRecipeVersion">
        /// The version of the Master Recipe. Maximum length: 255
        /// </param>
        /// <param name="pCellName">
        /// The name of the process cell. Maximum length: 255
        /// </param>
        public Request(string nId, string revision, string masterRecipeName, string masterRecipeVersion, string pCellName)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);
            ArgumentNullException.ThrowIfNull(masterRecipeName);
            ArgumentNullException.ThrowIfNull(masterRecipeVersion);
            ArgumentNullException.ThrowIfNull(pCellName);

            NId = nId;
            Revision = revision;
            MasterRecipeName = masterRecipeName;
            MasterRecipeVersion = masterRecipeVersion;
            PCellName = pCellName;
        }

        /// <summary>
        /// The natural identifier of the SBTaskDefinition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the SBTaskDefinition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the SBTaskDefinition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The revision of the SBTaskDefinition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The name of the Master Recipe. Maximum length: 255
        /// </summary>
        public string MasterRecipeName { get; }

        /// <summary>
        /// The version of the Master Recipe. Maximum length: 255
        /// </summary>
        public string MasterRecipeVersion { get; }

        /// <summary>
        /// The name of the formula. Maximum length: 255
        /// </summary>
        public string? FormulaName { get; init; }

        /// <summary>
        /// The version of the formula. Maximum length: 255
        /// </summary>
        public string? FormulaVersion { get; init; }

        /// <summary>
        /// The grouping of recipe formulas associated to the Master Recipe. Maximum length: 255
        /// </summary>
        public string? FormulaCategory { get; init; }

        /// <summary>
        /// The quantity of material that has to be produced executing the Master Recipe.
        /// </summary>
        public decimal? Quantity { get; init; }

        /// <summary>
        /// The name of the process cell. Maximum length: 255
        /// </summary>
        public string PCellName { get; }

        /// <summary>
        /// List of parameters that have to be added to the created SBTaskDefinition.
        /// </summary>
        public List<SBTaskDefinitionParameterType>? SBTaskDefinitionParameters { get; init; }

        /// <summary>
        /// If TRUE, each time a SBTask is created on the platform starting from the SBTask Definition,
        /// SIMATIC BATCH automatically creates a batch associated to the SBTask; if FALSE no batch is
        /// automatically created in SIMATIC BATCH.
        /// </summary>
        public bool? AutomaticBatchCreation { get; init; }
    }

    /// <summary>
    /// The result returned by CreateSBTaskDefinitionWithParameters.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the SBTaskDefinition.
        /// </summary>
        public Guid? TaskDefinitionId { get; init; }

        /// <summary>
        /// The list of the identifiers of all the parameters that have been added to the SIMATIC BATCH Task
        /// Definition.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
