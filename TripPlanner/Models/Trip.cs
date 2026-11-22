using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TripPlanner.Models;

public class Trip
{
    [Key]
    public int TripId { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Destinația este obligatorie")]
    public string Destination { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea este obligatorie")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de început este obligatorie")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Data de sfârșit este obligatorie")]
    public DateTime EndDate { get; set; }

    public string CreatorId { get; set; } = string.Empty;
    public virtual IdentityUser Creator { get; set; } = null!;

    public virtual ICollection<TripParticipant> TripParticipants { get; set; } = new List<TripParticipant>();
    public virtual ICollection<TripActivity> Activities { get; set; } = new List<TripActivity>();
    public virtual ICollection<AiSummary> AiSummaries { get; set; } = new List<AiSummary>();
}
