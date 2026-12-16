using PET_Data.Models;

namespace PET_Data.Interface
{
    public interface IExpenseCellRepository
    {
        public Task<List<ExpenseCell>> Get(DateTime date);
        public Task<(bool, string)> Save(ExpenseCell expenseCell);
        public Task<(bool, string)> Update(ExpenseCell expenseCell);
        public Task<ExpenseCell?> Find(Guid Id);
    }
}
