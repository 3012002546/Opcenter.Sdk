using Opcenter.Sdk.MasterData.Entitys.Types.CT_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Updates a SBTaskDefinition.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class UpdateSBTaskDefinition
    : AppCommandBase<UpdateSBTaskDefinition, UpdateSBTaskDefinition.Request, UpdateSBTaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSBTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSBTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the SBTaskDefinition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the SBTaskDefinition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the SBTaskDefinition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the SBTaskDefinition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The name of the Master Recipe. Maximum length: 255
        /// </summary>
        public string? MasterRecipeName { get; init; }

        /// <summary>
        /// The version of the Master Recipe. Maximum length: 255
        /// </summary>
        public string? MasterRecipeVersion { get; init; }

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
        /// The default value of the Master Recipe product quantity.
        /// </summary>
        public decimal? Quantity { get; init; }

        /// <summary>
        /// The name of the process cell. Maximum length: 255
        /// </summary>
        public string? PCellName { get; init; }

        /// <summary>
        /// If TRUE, each time a SBTask is created on the platform starting from the SBTask Definition,
        /// SIMATIC BATCH automatically creates a batch associated to the SBTask; if FALSE no batch is
        /// automatically created in SIMATIC BATCH.
        /// </summary>
        public bool? AutomaticBatchCreation { get; init; }

        /// <summary>
        /// The list of SBTaskDefinition parameters that have to be created updated or deleted. The system
        /// automatically deletes all the Parameters that belongs to the Task Definition and that are not
        /// explicitly passed in input.
        /// </summary>
        public List<SBTaskDefinitionParameterType>? SBTaskDefinitionParameters { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateSBTaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of identifier of all the parameters that have been added/updated to the SBTaskDefinition.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
