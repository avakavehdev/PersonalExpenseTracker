using Microsoft.EntityFrameworkCore;
using PET_Data.Interface;
using PET_Data.Models.MonthDescription;

namespace PET_Data.Repository.EFRepository
{
    public class EFMonthDescriptionRepository : IMonthDescriptionRepository
    {
        private PET_DbContext _context;

        public EFMonthDescriptionRepository(PET_DbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task<MonthDescription?> Get(DateTime date)
        {
            MonthDescription? m = await _context.MonthDescriptions.FirstOrDefaultAsync(x => x.Year == date.Year && x.Month == date.Month);
            return m;
        }

        public async Task<bool> SaveUpdate(MonthDescription monthDescription)
        {
            try
            {
                MonthDescription? existing = await _context.MonthDescriptions.AsNoTracking().FirstOrDefaultAsync(x =>
                        x.Year == monthDescription.Year &&
                        x.Month == monthDescription.Month);

                if (existing is null)
                {
                    _context.MonthDescriptions.Add(monthDescription);
                }
                else
                {
                    _context.MonthDescriptions.Update(monthDescription);

                }

                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

// Track: vaghti mikhay chandta amaliat e efcore ee posht e ham ruye ye entity anjam bedi, error mide 

// Server side: API, Controller, and EF Core
// Client side: WPF and REST repository