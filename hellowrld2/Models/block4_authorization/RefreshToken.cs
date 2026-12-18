using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hellowrld2.Models;

[Table("refresh_tokens")]
public class RefreshToken
{
    [Key] [Column("id")] public Guid Id { get; set; }

    [Required] [Column("token")] public string Token { get; set; } = null!;

    [Required] [Column("user_id")] public Guid UserId { get; set; }

    [Required] [Column("expires_at")] public DateTime ExpiresAt { get; set; }
    [Required] [Column("is_valid")] public bool IsValid { get; set; } = true;

    [ForeignKey("UserId")] public virtual User User { get; set; } = null!;
    
}