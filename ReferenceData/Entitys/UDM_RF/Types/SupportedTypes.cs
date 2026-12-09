namespace Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

/// <summary>
/// Represents the type of a property or a user field.
/// </summary>
public enum SupportedTypes
{
    /// <summary>
    /// Represents a .NET corresponding type eg. System.String.
    /// </summary>
    String = 1,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.Byte.
    /// </summary>
    Tinyint = 2,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.Int16.
    /// </summary>
    Smallint = 3,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.Int32.
    /// </summary>
    Int = 4,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.Int64.
    /// </summary>
    Bigint = 5,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.Decimal.
    /// </summary>
    Decimal = 6,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.Boolean.
    /// </summary>
    Bool = 7,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.DateTimeOffset.
    /// </summary>
    Datetime = 8,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.Guid.
    /// </summary>
    GUID = 9,

    /// <summary>
    /// Represents a .NET corresponding type eg. System.TimeSpan.
    /// </summary>
    Timespan = 10,

    /// <summary>
    /// Represents a Quantity type ie. a type made of a UoMNId and a value of type decimal.
    /// </summary>
    Quantity = 11
}
