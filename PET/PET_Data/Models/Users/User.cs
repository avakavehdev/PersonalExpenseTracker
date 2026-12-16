using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Text;

namespace PET_Data.Models
{
    [Table("Users")]
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(UserName), IsUnique = true)]
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(256), EmailAddress]
        public string Email { get; set; } = default!;        // stored lowercase, used to log in
        [Required, MinLength(3), MaxLength(50)]
        [RegularExpression(@"^[a-z0-9._-]+$", ErrorMessage = "Use lowercase letters, digits, '.', '_' or '-'.")]
        public string UserName { get; set; } = default!;        // stored lowercase, used to log in

        [Required, MaxLength(100)]
        public string DisplayName { get; set; } = default!;

        [Required, MaxLength(64)]
        public byte[] PasswordHash { get; set; } = default!;

        [Required, MaxLength(16)]
        public byte[] PasswordSalt { get; set; } = default!; // unique random salt per user

        public bool IsActive { get; set; } = true;           // deactivate instead of deleting
        public int FailedLoginCount { get; set; }
        public DateTime? LockoutEndUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAtUtc { get; set; }

        public int RoleId { get; set; }
        [ForeignKey(nameof(RoleId))]
        public Role Role { get; set; } = default!;

        public List<RefreshToken> RefreshTokens { get; set; } = new();
    }
}
