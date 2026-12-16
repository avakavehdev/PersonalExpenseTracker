using Microsoft.EntityFrameworkCore;
using PET_Data;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_API.EFRepository
{
    public class EFExpenseCategoryRepository : IExpenseCategoryRepository
    {
        private PET_DbContext dbcontext;

        public EFExpenseCategoryRepository(PET_DbContext _dbContext)
        {
            dbcontext = _dbContext;
        }
   
        public async Task<ExpenseCategory?> Find(Guid Id)
        {
            ExpenseCategory? category = await dbcontext.ExpenseCategories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == Id);
            return category;
        }

        public async Task<List<ExpenseCategory>> Get()
        {
            return await dbcontext.ExpenseCategories
                 .ToListAsync();
        }

        public async Task<(bool, string)> Save(ExpenseCategory category)
        {
            try
            {
                dbcontext.ExpenseCategories.Add(category);
                await dbcontext.SaveChangesAsync();
                return (true, "Saved");
            }
            catch (Exception ex)
            {
                return (false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        public async Task<(bool, string)> Update(ExpenseCategory category)
        {
            try
            {
                dbcontext.ExpenseCategories.Update(category);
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

//RestExpenseCategoryRepository darkhast e data az API mikone
//vali EFExpenseCategoryRepository az database
