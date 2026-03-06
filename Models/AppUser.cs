using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace golovin.Models;

[Table("app_users")]
public class AppUser
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("name")]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Column("email")]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Column("password_hash")]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("address")]
    [MaxLength(255)]
    public string? Address { get; set; }

    [Column("created_at")]
    public DateTimeOffset? CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("is_active")]
    public bool? IsActive { get; set; } = true;
}
