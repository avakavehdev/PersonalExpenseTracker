using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PET_Data.Models
{
    /// <summary>A user-defined column in the grid (Food, Coffee, Gym, ...).</summary>
    [Table("ExpenseCategories")]
    [Index(nameof(UserId), nameof(Name), IsUnique = true)]   // no duplicate column names per user
    [Index(nameof(UserId), nameof(SortOrder), IsUnique = true)]
    public class ExpenseCategory
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>null = system category shared by all users.</summary>
        public Guid? UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }


        [Required, MaxLength(60)]
        public string Name { get; set; } = default!;

        [MaxLength(60)]
        public string? Icon { get; set; }

        public int SortOrder { get; set; }

        /// <summary>Soft delete: hidden from new months, but old values stay valid.</summary>
        public bool IsArchived { get; set; }
        [NotMapped]
        public bool IsSystem => UserId == null;
    }

}
// todo: hidden kardan e Category!

/*
 EXAMPLE DATA (the columns of the grid)

 Id | UserId | Name           | SortOrder | IsArchived | IsFixed
 ---+--------+----------------+-----------+------------+--------
 C1 | omid   | Food           | 1         | false      | false
 C2 | omid   | Coffee         | 2         | false      | false
 C3 | omid   | Books          | 3         | false      | false
 C4 | omid   | Fixed Expenses | 4         | false      | true

 Each user has their own categories.
 Archiving a category hides the column, but its cells keep their data.
*/