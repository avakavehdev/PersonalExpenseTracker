using PET_Data.Models;

namespace PET_Data.Interface
{
    public interface IIncomeSourceRepository
    {
        Task<(bool, string)> Save(IncomeSource incomeSource);

        Task<List<IncomeSource>> GetAsync();
    }
}
