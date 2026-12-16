using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PET_Data.Models
{
    [Table("Roles")]
    [Index(nameof(Name), IsUnique = true)]
    public class Role
    {
        [Key]                                                // identity: new roles get an Id automatically
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = default!;

        [MaxLength(200)]
        public string? Description { get; set; }

        /// <summary>Built-in role: can't be renamed or deleted (Admin, User).</summary>
        public bool IsSystem { get; set; }

        /// <summary>Role given to newly registered users. Only one role can be the default.</summary>
        public bool IsDefault { get; set; }

        public List<User> Users { get; set; } = new();
    }
}
