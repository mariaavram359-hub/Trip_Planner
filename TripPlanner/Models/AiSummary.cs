using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;

public class AiSummary
{
    [Key]
    public int SummaryId { get; set; }

    public int TripId { get; set; }
    public virtual Trip Trip { get; set; } = null!;

    public string Content { get; set; } = string.Empty;

    public DateTime GeneratedAt { get; set; } = DateTime.Now;

    public bool NoRecentActivity { get; set; }
}