using PET_Data.Models;

namespace PET_Data.Interface
{
    public interface IExpenseRowRepository
    {
        public Task<List<ExpenseRow>> Get(DateTime date);
        public Task<(bool, string)> Save(ExpenseRow expenseEntry);
        public Task<(bool, string)> Update(ExpenseRow expenseEntry);
        public Task<ExpenseRow?> Find(Guid Id);
    }
}
