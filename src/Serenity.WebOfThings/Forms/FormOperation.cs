namespace Serenity.WebOfThings.Forms;

/// <summary>
/// Represents the FormOperation enum.
/// </summary>
[Flags]
public enum FormOperation
{
    /// <summary>
    /// Represents the None operation.
    /// </summary>
    None = 0,
    /// <summary>
    /// Represents the Read Property operation.
    /// </summary>
    ReadProperty = 1 << 0,
    /// <summary>
    /// Represents the Write Property operation.
    /// </summary>
    WriteProperty = 1 << 1,
    /// <summary>
    /// Represents the Observe Property operation.
    /// </summary>
    ObserveProperty = 1 << 2,
    /// <summary>
    /// Represents the Unobserve Property operation.
    /// </summary>
    UnobserveProperty = 1 << 3,
    /// <summary>
    /// Represents the Invoke Action operation.
    /// </summary>
    InvokeAction = 1 << 4,
    /// <summary>
    /// Represents the Query Action operation.
    /// </summary>
    QueryAction = 1 << 5,
    /// <summary>
    /// Represents the Cancel Action operation.
    /// </summary>
    CancelAction = 1 << 6,
    /// <summary>
    /// Represents the Subscribe Event operation.
    /// </summary>
    SubscribeEvent = 1 << 7,
    /// <summary>
    /// Represents the Unsubscribe Event operation.
    /// </summary>
    UnsubscribeEvent = 1 << 8,
    /// <summary>
    /// Represents the Read All Properties operation.
    /// </summary>
    ReadAllProperties = 1 << 9,
    /// <summary>
    /// Represents the Write All Properties operation.
    /// </summary>
    WriteAllProperties = 1 << 10,
    /// <summary>
    /// Represents the Observe All Properties operation.
    /// </summary>
    ObserveAllProperties = 1 << 11,
    /// <summary>
    /// Represents the Unobserve All Properties operation.
    /// </summary>
    UnobserveAllProperties = 1 << 12,
    /// <summary>
    /// Represents the Read Multiple Properties operation.
    /// </summary>
    ReadMultipleProperties = 1 << 13,
    /// <summary>
    /// Represents the Write Multiple Properties operation.
    /// </summary>
    WriteMultipleProperties = 1 << 14,
    /// <summary>
    /// Represents the Query All Actions operation.
    /// </summary>
    QueryAllActions = 1 << 15,
    /// <summary>
    /// Represents the Subscribe All Events operation.
    /// </summary>
    SubscribeAllEvents = 1 << 16,
    /// <summary>
    /// Represents the Unsubscribe All Events operation.
    /// </summary>
    UnsubscribeAllEvents = 1 << 17,
}
