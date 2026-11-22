using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace TripPlanner.Models;

public class Comment
{
    [Key]
    public int CommentId { get; set; }

    public int ActivityId { get; set; }
    public virtual TripActivity Activity { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public virtual IdentityUser User { get; set; } = null!;

    [Required(ErrorMessage = "Textul comentariului este obligatoriu")]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}