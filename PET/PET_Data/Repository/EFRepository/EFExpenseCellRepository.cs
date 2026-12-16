using Microsoft.EntityFrameworkCore;
using PET_Data;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_API.EFRepository
{
    public class EFExpenseCellRepository : IExpenseCellRepository
    {
        private PET_DbContext dbcontext;

        public EFExpenseCellRepository(PET_DbContext _dbContext)
        {
            dbcontext = _dbContext;
        }
   
        public async Task<ExpenseCell?> Find(Guid Id)
        {
            ExpenseCell? cell = await dbcontext.ExpenseCells.AsNoTracking().FirstOrDefaultAsync(x => x.Id == Id);
            return cell;
        }

        public async Task<List<ExpenseCell>> Get(DateTime date)
        {
            return await dbcontext.ExpenseCells
                 .Where(x => x.Date.Value.Month == date.Month && x.Date.Value.Year == date.Year)
                 .ToListAsync();
        }

        public async Task<(bool, string)> Save(ExpenseCell cell)
        {
            try
            {
                dbcontext.ExpenseCells.Add(cell);
                await dbcontext.SaveChangesAsync();
                return (true, "Saved");
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message);
            }

            // Todo: errormessage
        }

        public async Task<(bool, string)> Update(ExpenseCell cell)
        {
            try
            {
                dbcontext.ExpenseCells.Update(cell);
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
