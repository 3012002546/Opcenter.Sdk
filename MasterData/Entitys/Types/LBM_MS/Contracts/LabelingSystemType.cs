namespace Opcenter.Sdk.MasterData.Entitys.Types.LBM_MS.Contracts;

/// <summary>
/// Defines the type of printing action to be made.
/// </summary>
public enum LabelingSystemType
{
    /// <summary>
    /// Defines the raising of the printing event.
    /// </summary>
    EventOnly = 1,

    /// <summary>
    /// Defines the printing to printer action.
    /// </summary>
    Printer,

    /// <summary>
    /// Defines the printing to file action.
    /// </summary>
    File
}
