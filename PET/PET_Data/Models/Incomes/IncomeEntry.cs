using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PET_Data.Models;

/// <summary>An amount received from one source in one month.</summary>
[Table("IncomeEntries")]
[Index(nameof(IncomeSourceId), nameof(ReferenceMonth))]  // "income of this source in this month"
[Index(nameof(ReferenceMonth))]                          // monthly totals
public class IncomeEntry
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Precision(18, 2)]
    public decimal Amount { get; set; }

    public DateTime ReferenceMonth { get; set; }

    public Guid IncomeSourceId { get; set; }
    [ForeignKey(nameof(IncomeSourceId))]
    public IncomeSource IncomeSource { get; set; } = default!;
}