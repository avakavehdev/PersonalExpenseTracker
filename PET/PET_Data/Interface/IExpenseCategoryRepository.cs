using PET_Data.Models;

namespace PET_Data.Interface
{
    public interface IExpenseCategoryRepository
    {
        public Task<List<ExpenseCategory>> Get();
        public Task<(bool, string)> Save(ExpenseCategory expenseCategory);
        public Task<(bool, string)> Update(ExpenseCategory expenseCategory);
        public Task<ExpenseCategory?> Find(Guid Id);
    }
}
