using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PET_Data.Models;

[Table("ExpenseRows")]
[Index(nameof(UserId), nameof(ReferenceMonth))]          // "all rows of this user for this month"
public class ExpenseRow
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    // UserId and User are required!
    public Guid? UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    public User? User { get; set; } = default!;

    public DateTime ReferenceMonth { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public int RowOrder { get; set; }

    public List<ExpenseCell> Cells { get; set; } = new();
}
/*
 EXAMPLE DATA (the lines of the grid)

 Id | UserId | ReferenceMonth | Description         | RowOrder
 ---+--------+----------------+---------------------+---------
 R1 | omid   | 2026-11        | Weekend shopping    | 1
 R2 | omid   | 2026-11        | Dinner with friends | 2
 R3 | omid   | 2026-11        | Monthly bills       | 3

 A row only groups cells for one user and one month.
 The amounts themselves are stored in ExpenseCell.
*/