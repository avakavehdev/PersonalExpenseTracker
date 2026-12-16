using PET_Data.Models;

namespace PET_Data.Interface
{
    public interface IIncomeEntryRepository
    {
        Task<(bool, string)> SaveAsync(IncomeEntry incomeEntry);

        Task<(bool, string)> DeleteAsync(Guid id);

        Task<List<IncomeEntry>> GetAsync();

        Task<List<IncomeEntry>> GetAsync(int year, int month);
    }
}
