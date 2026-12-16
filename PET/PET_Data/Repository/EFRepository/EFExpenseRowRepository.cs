using Microsoft.EntityFrameworkCore;
using PET_Data;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_API.EFRepository
{
    public class EFExpenseRowRepository : IExpenseRowRepository
    {
        private PET_DbContext dbcontext;

        public EFExpenseRowRepository(PET_DbContext _dbContext)
        {
            dbcontext = _dbContext;
        }
   
        public async Task<ExpenseRow?> Find(Guid Id)
        {
            ExpenseRow? expense = await dbcontext.ExpenseRows.AsNoTracking().FirstOrDefaultAsync(x => x.Id == Id);
            return expense;
        }

        public async Task<List<ExpenseRow>> Get(DateTime date)
        {
            return await dbcontext.ExpenseRows
                 .Where(x => x.ReferenceMonth.Month == date.Month && x.ReferenceMonth.Year == date.Year)
                 .OrderBy(x => x.RowOrder)
                 .ToListAsync();
        }

        public async Task<(bool, string)> Save(ExpenseRow expense)
        {
            try
            {
                dbcontext.ExpenseRows.Add(expense);
                await dbcontext.SaveChangesAsync();
                return (true, "Saved");
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public async Task<(bool, string)> Update(ExpenseRow expense)
        {
            try
            {
                dbcontext.ExpenseRows.Update(expense);
                await dbcontext.SaveChangesAsync();
                return (true, "Edited");
            }
            catch (Exception ex) 
            {
                return (false, ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}

//RestExpenseRepository darkhast e data az API mikone
//vali EFExpenseRepository az database
