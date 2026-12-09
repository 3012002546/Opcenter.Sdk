namespace Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts;

/// <summary>
/// The possible data types of an Opc UA Automation Node Type Parameter.
/// </summary>
public enum OpcUaNodeDataType
{
    /// <summary>
    /// Corresponds to the .NET type: System.Boolean
    /// </summary>
    Bool,

    /// <summary>
    /// Corresponds to the .NET type: System.Int16
    /// </summary>
    Int,

    /// <summary>
    /// Corresponds to the .NET type: System.Int32
    /// </summary>
    DInt,

    /// <summary>
    /// Corresponds to the .NET type: System.Int64
    /// </summary>
    LInt,

    /// <summary>
    /// Corresponds to the .NET type: System.Double
    /// </summary>
    LReal,

    /// <summary>
    /// Corresponds to the .NET type: System.DateTime
    /// </summary>
    Datetime,

    /// <summary>
    /// Corresponds to the .NET type: System.String
    /// </summary>
    String,

    /// <summary>
    /// Corresponds to the .NET type: System.Byte
    /// </summary>
    Byte,

    /// <summary>
    /// Corresponds to the .NET type: System.sbyte
    /// </summary>
    SInt,

    /// <summary>
    /// Corresponds to the .NET type: System.float
    /// </summary>
    Real,

    /// <summary>
    /// Corresponds to the .NET type: System.ushort
    /// </summary>
    UInt,

    /// <summary>
    /// Corresponds to the .NET type: System.uint
    /// </summary>
    UDint,

    /// <summary>
    /// Corresponds to the .NET type: System.ulong
    /// </summary>
    ULInt,

    /// <summary>
    /// The the Automation Node is not one of the nodes to be bound to an Automation Node Instance Parameter.
    /// </summary>
    NotSupported
}
