using MarinaHarborOps.Core.Enums;

namespace MarinaHarborOps.Core.Models;

/// <summary>
/// Represents a technical team in the marina.
/// </summary>
public class TechnicalTeam : BaseEntity
{
    /// <summary>
    /// Name of the technical team.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the team's expertise.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Current availability status of the team.
    /// </summary>
    public TechnicalTeamAvailability Availability { get; set; }

    /// <summary>
    /// Team leader's name.
    /// </summary>
    public string? TeamLeader { get; set; }

    /// <summary>
    /// Contact phone number for the team.
    /// </summary>
    public string? ContactPhone { get; set; }

    /// <summary>
    /// Contact email for the team.
    /// </summary>
    public string? ContactEmail { get; set; }

    /// <summary>
    /// Number of team members.
    /// </summary>
    public int TeamSize { get; set; }

    /// <summary>
    /// Specializations of the team (comma-separated or JSON).
    /// </summary>
    public string? Specializations { get; set; }

    /// <summary>
    /// Whether the team is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Navigation property for technical requests assigned to this team.
    /// </summary>
    public ICollection<TechnicalRequest> TechnicalRequests { get; set; } = new List<TechnicalRequest>();
}
