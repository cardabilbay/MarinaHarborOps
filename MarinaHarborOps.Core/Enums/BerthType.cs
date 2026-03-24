namespace MarinaHarborOps.Core.Enums;

/// <summary>
/// Represents the type/size category of a berth.
/// </summary>
public enum BerthType
{
    /// <summary>
    /// Small berth for vessels up to 10 meters.
    /// </summary>
    Small = 1,

    /// <summary>
    /// Medium berth for vessels 10-20 meters.
    /// </summary>
    Medium = 2,

    /// <summary>
    /// Large berth for vessels 20-30 meters.
    /// </summary>
    Large = 3,

    /// <summary>
    /// Extra large berth for vessels over 30 meters.
    /// </summary>
    ExtraLarge = 4,

    /// <summary>
    /// VIP berth with premium services.
    /// </summary>
    VIP = 5
}
