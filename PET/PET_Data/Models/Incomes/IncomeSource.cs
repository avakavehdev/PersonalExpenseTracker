using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PET_Data.Models;

/// <summary>A source of income (Main Job, Mini Job, ...). Owned by one user.</summary>
[Table("IncomeSources")]
[Index(nameof(UserId), nameof(Name), IsUnique = true)]   // no duplicate source names per user
[Index(nameof(UserId), nameof(SortOrder), IsUnique = true)]
public class IncomeSource
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = default!;

    [Required, MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    /// <summary>Soft delete: inactive sources are hidden, but past income stays valid.</summary>
    public bool IsActive { get; set; } = true;

    public ICollection<IncomeEntry> IncomeEntries { get; set; } = [];
}