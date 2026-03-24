namespace MarinaHarborOps.Core.Enums;

/// <summary>
/// Represents the roles available in the marina operations system.
/// These correspond to AppRole entries in the database.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Boat or yacht owner who can request services and bookings.
    /// </summary>
    Owner = 1,

    /// <summary>
    /// Marina operator who approves bookings and technical requests.
    /// </summary>
    Operator = 2,

    /// <summary>
    /// Technical team member who handles technical support requests.
    /// </summary>
    TechnicalTeam = 3,

    /// <summary>
    /// System administrator with full access.
    /// </summary>
    Admin = 4
}

/// <summary>
/// Extension methods for UserRole enum.
/// </summary>
public static class UserRoleExtensions
{
    /// <summary>
    /// Gets the role name for the specified UserRole.
    /// </summary>
    public static string GetRoleName(this UserRole role) => role switch
    {
        UserRole.Owner => "Owner",
        UserRole.Operator => "Operator",
        UserRole.TechnicalTeam => "TechnicalTeam",
        UserRole.Admin => "Admin",
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };

    /// <summary>
    /// Gets the description for the specified UserRole.
    /// </summary>
    public static string GetDescription(this UserRole role) => role switch
    {
        UserRole.Owner => "Boat or yacht owner who can request services and bookings",
        UserRole.Operator => "Marina operator who approves bookings and technical requests",
        UserRole.TechnicalTeam => "Technical team member who handles technical support requests",
        UserRole.Admin => "System administrator with full access",
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };
}

/// <summary>
/// Constants for role names used in the system.
/// </summary>
public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Operator = "Operator";
    public const string Owner = "Owner";
    public const string TechnicalTeam = "TechnicalTeam";
}

