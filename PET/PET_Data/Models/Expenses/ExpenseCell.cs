using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PET_Data.Models
{
    [Table("ExpenseCells")]
    [Index(nameof(Date))]                                    // Golden Days / date-range queries
    [Index(nameof(CategoryId))]
    public class ExpenseCell
    {
        [Key]
        public Guid Id { get; set; }
        public Guid RowId { get; set; }
        public Guid CategoryId { get; set; }

        /// <summary>null = use the category's IsRemovable value.</summary>
        public bool? IsRemovableExpense { get; set; }
        /// <summary>Replaces the hard-coded "Fixed Expenses" column.</summary>
        public bool? IsFixedExpense { get; set; }
        [Precision(18, 2)]
        public decimal Amount { get; set; }

        /// <summary>The day this amount was spent. Each cell has its own date.</summary>
        [Column(TypeName = "date")]
        public DateTime? Date { get; set; }

        [ForeignKey(nameof(RowId))]
        public ExpenseRow Entry { get; set; } = default!;

        [ForeignKey(nameof(CategoryId))]
        public ExpenseCategory Category { get; set; } = default!;
    }
}
/*
 EXAMPLE DATA (the amounts, each with its own date)

 RowId | CategoryId  | Amount | Date
 ------+-------------+--------+-----------
 R1    | C1 (Food)   | 600    | 2026-11-03
 R1    | C3 (Books)  | 900    | 2026-11-05
 R2    | C1 (Food)   | 500    | 2026-11-10
 R2    | C2 (Coffee) | 80     | 2026-11-12
 R3    | C4 (Fixed)  | 9000   | 2026-11-01

 The key is (RowId, CategoryId): a row has at most one amount per category.
 A missing record means an empty cell in the grid.

 Resulting grid:
       | Food | Coffee | Books | Fixed Expenses
 ------+------+--------+-------+---------------
 R1    | 600  |        | 900   |
 R2    | 500  | 80     |       |
 R3    |      |        |       | 9000
 ------+------+--------+-------+---------------
 Total | 1100 | 80     | 900   | 9000
*/