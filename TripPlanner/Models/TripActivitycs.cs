using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TripPlanner.Models;

public class TripActivity
{
    [Key]
    public int ActivityId { get; set; }

    public int TripId { get; set; }
    public virtual Trip Trip { get; set; } = null!;

    [Required(ErrorMessage = "Titlul activității este obligatoriu")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea este obligatorie")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Statusul este obligatoriu")]
    public string Status { get; set; } = "De făcut";

    [Required(ErrorMessage = "Data de început este obligatorie")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Data de finalizare este obligatorie")]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Tipul conținutului media este obligatoriu")]
    public string MediaType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Conținutul media este obligatoriu")]
    public string MediaContent { get; set; } = string.Empty;

    public string? AssignedUserId { get; set; }
    public virtual IdentityUser? AssignedUser { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}