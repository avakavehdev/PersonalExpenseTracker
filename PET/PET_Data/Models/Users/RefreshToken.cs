using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PET_Data.Models
{
    /// <summary>Long-lived token used to get new JWT access tokens. Only its hash is stored.</summary>
    [Table("RefreshTokens")]
    [Index(nameof(TokenHash), IsUnique = true)]
    public class RefreshToken
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = default!;

        [Required, MaxLength(64)]
        public string TokenHash { get; set; } = default!;    // SHA-256 of the real token

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAtUtc { get; set; }

        [MaxLength(45)] public string? CreatedByIp { get; set; }
        public DateTime? RevokedAtUtc { get; set; }
        [MaxLength(45)] public string? RevokedByIp { get; set; }
        [MaxLength(64)] public string? ReplacedByTokenHash { get; set; }   // set when rotated

        [NotMapped] public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;
        [NotMapped] public bool IsActive => RevokedAtUtc == null && !IsExpired;
    }
}
