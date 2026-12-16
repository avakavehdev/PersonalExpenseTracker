using Microsoft.EntityFrameworkCore;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_Data.Repository.EFRepository
{
    public class EFIncomeSourceRepository : IIncomeSourceRepository
    {
        private PET_DbContext _context;
        public EFIncomeSourceRepository(PET_DbContext context)
        {
            _context = context;
        }

        public async Task<List<IncomeSource>> GetAsync()
        {
            List<IncomeSource> DbSources = await _context.IncomeSources.ToListAsync();
            return DbSources;
        }

        public async Task<(bool, string)> Save(IncomeSource incomeSource)
        {
            bool isSaved = false;
            string message = "";

            try
            {
                _context.IncomeSources.Add(incomeSource);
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
    }
}
