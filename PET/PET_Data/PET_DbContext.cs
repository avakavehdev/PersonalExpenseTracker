using Microsoft.EntityFrameworkCore;
using PET_Data.Models;
using PET_Data.Models.MonthDescription;

namespace PET_Data
{
    public class PET_DbContext :DbContext
    {
        public PET_DbContext(DbContextOptions options):base (options)
        {
            
        }
        public DbSet<ExpenseRow> ExpenseRows { get; set; }
        public DbSet<ExpenseCell> ExpenseCells { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<IncomeEntry> IncomeEntries { get; set; }
        public DbSet<IncomeSource> IncomeSources { get; set; }
        public DbSet<MonthDescription> MonthDescriptions { get; set; }
        public DbSet<User> Users {  get; set; }
        public DbSet<Role> Roles {  get; set; }
        public DbSet<RefreshToken> RefreshTokens {  get; set; }
    }
}
