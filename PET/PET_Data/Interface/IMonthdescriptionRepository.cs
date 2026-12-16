using PET_Data.Models.MonthDescription;

namespace PET_Data.Interface
{
    public interface IMonthDescriptionRepository
    {
        public Task<MonthDescription?> Get(DateTime date);
        public Task<bool> SaveUpdate(MonthDescription monthDescription);
    }
}
