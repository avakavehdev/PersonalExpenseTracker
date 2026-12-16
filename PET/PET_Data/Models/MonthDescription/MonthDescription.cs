using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PET_Data.Models.MonthDescription;

/// <summary>Per-month notes and the Golden Days count for one user.</summary>
[Table("MonthDescriptions")]
[Index(nameof(UserId), nameof(Year), nameof(Month), IsUnique = true)]   // one record per user per month
public class MonthDescription
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = default!;

    [Range(2000, 2200)]
    public int Year { get; set; }

    [Range(1, 12)]
    public int Month { get; set; }

    [MaxLength(2000)]
    public string? Note { get; set; }

    /// <summary>This value is entered manually by the user.</summary>
    [Range(0, 31)]
    public int GoldenDays { get; set; }
}