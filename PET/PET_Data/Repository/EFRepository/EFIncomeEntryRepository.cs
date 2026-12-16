using Microsoft.EntityFrameworkCore;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_Data.Repository.EFRepository
{
    public class EFIncomeEntryRepository : IIncomeEntryRepository
    {
        private PET_DbContext _context;
        public EFIncomeEntryRepository(PET_DbContext context)
        {
            _context = context;
        }

        public async Task<List<IncomeEntry>> GetAsync()
        {
            List<IncomeEntry> DbSources = await _context.IncomeEntries.Include(s => s.IncomeSource).ToListAsync();
            return DbSources;
        }

        public async Task<List<IncomeEntry>> GetAsync(int year, int month)
        {
            List<IncomeEntry> dbIncomeEntries = await _context.IncomeEntries.Include(s => s.IncomeSource).Where(i => i.ReferenceMonth.Month == month && i.ReferenceMonth.Year == year).ToListAsync();

            return dbIncomeEntries;
        }

        public async Task<(bool, string)> SaveAsync(IncomeEntry incomeEntry)
        {
            bool isSaved = false;
            string message = "";

            try
            {
                bool isExisted = await _context.IncomeEntries.AsNoTracking().Where(i => i.Id == incomeEntry.Id).AnyAsync();

                if(isExisted)
                {
                    _context.IncomeEntries.Update(incomeEntry);
                }
                else
                {
                    _context.IncomeEntries.Add(incomeEntry);

                }
                await _context.SaveChangesAsync();
                isSaved = true;
            }

            catch (Exception ex)
            {
#if DEBUG
                message = ex.InnerException == null ? ex.Message : ex.InnerException.Message;
#else
                message = "Error!";
#endif
            }
            return (isSaved, message);
        }

        public async Task<(bool, string)> DeleteAsync(Guid id)
        {
            bool isDeleted = false;
            string message = "";

            try
            {
                IncomeEntry? incomeEntry = await _context.IncomeEntries.AsNoTracking().FirstOrDefaultAsync(i => i.Id == id);

                if (incomeEntry == null)
                {
                    return (false, "This income entry could not be found.");
                }

                _context.IncomeEntries.Remove(incomeEntry);

                await _context.SaveChangesAsync();
                isDeleted = true;
                message = "The income entry was deleted successfully.";
            }

            catch (Exception ex)
            {
#if DEBUG
                message = ex.InnerException == null ? ex.Message : ex.InnerException.Message;
#else
                message = "Error!";
#endif
            }
            return (isDeleted, message);
        }
    }
}
