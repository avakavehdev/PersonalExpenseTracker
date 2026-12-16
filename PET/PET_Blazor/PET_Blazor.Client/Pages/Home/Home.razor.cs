using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using PET_Core.Utilities;
using PET_Data.DataTransferObjects;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_Blazor.Client.Pages.Home;

public partial class Home : ComponentBase
{
    #region Injected Repositories

    [Inject]
    private IExpenseCategoryRepository Rest_ExpenseCategory_Rep { get; set; }

    [Inject]
    private IExpenseRowRepository Rest_ExpenseRow_Rep { get; set; }

    #endregion

    #region Month and Year Selection

    public List<int> Years;

    public int SelectedYear { get; set; }

    public List<MonthItem> Months;

    public int SelectedMonth { get; set; }

    #endregion

    #region Expense Grid

    public List<ExpenseRow> ExpenseRows { get; set; } = new List<ExpenseRow>();

    public List<ExpenseCategory> VisibleCategories = new List<ExpenseCategory>();

    private int _lastRowOrder = -1;
    private int _currentRowOrder;
    private int _currentCategoryOrder;

    #endregion

    #region Page Initialization

    protected override async Task OnInitializedAsync()
    {
        Years = DateHelper.Years;
        Months = DateHelper.Months;

        SelectedYear = DateTime.Now.Year;
        SelectedMonth = DateTime.Now.Month;

        DateTime date = new DateTime(SelectedYear, SelectedMonth, 1);
        ExpenseRows = await Rest_ExpenseRow_Rep.Get(date);

        if (ExpenseRows is not null)
            if (ExpenseRows.Count == 0)
            {
                await AddNewRow();
            }
            else
            {
                _lastRowOrder = ExpenseRows.Max(r => r.RowOrder);
            }

        VisibleCategories = await Rest_ExpenseCategory_Rep.Get();
    }

    private void SetCurrentRowAndCategoryOrder(ExpenseRow currentRow, ExpenseCategory currentCategory)
    {
        _currentRowOrder = currentRow.RowOrder;
        _currentCategoryOrder = currentCategory.SortOrder;
    }

    #endregion

    #region Create an Expense Row

    private async Task<ExpenseRow?> AddNewRow()
    {
        _lastRowOrder++;
        DateTime rowCreatedAt = new DateTime(SelectedYear, SelectedMonth, 1);

        ExpenseRow newRow = new ExpenseRow
        {
            Id = Guid.NewGuid(),
            RowOrder = _lastRowOrder,
            ReferenceMonth = rowCreatedAt,
        };

        (bool saveStatus, string message) = await Rest_ExpenseRow_Rep.Save(newRow);

        if (saveStatus is true)
        {
            ExpenseRows.Add(newRow);
            return newRow;
        }
        else
        {

        }

        return null;
    }

    #endregion

    #region Keyboard Navigation and Focus

    private (ExpenseRow newRow, ExpenseCategory category)? pendingFocus;

    private readonly Dictionary<(ExpenseRow row, ExpenseCategory category), ElementReference> InputByRowAndCategory = new();

    private async Task Cell_KeyPress(KeyboardEventArgs eventArgs, ExpenseRow row, ExpenseCategory category)
    {
        string key = eventArgs.Key;
        ExpenseRow? newRow = row;
        ExpenseCategory? newCategory = category;

        if (key.Contains("Enter"))
        {
            newRow = new ExpenseRow();
            if (_lastRowOrder == _currentRowOrder)
            {
                newRow = await AddNewRow();
                if (newRow is null) return;
            }
            else
            {
                newRow = ExpenseRows.FirstOrDefault(r => r.RowOrder == _currentRowOrder + 1);
            }
        }
        else if (key.Contains("ArrowRight"))
        {
            newCategory = VisibleCategories.FirstOrDefault(c => c.SortOrder == _currentCategoryOrder + 1);
            if (newCategory is null)
                return;
        }
        else if (key.Contains("ArrowLeft"))
        {
            newCategory = VisibleCategories.FirstOrDefault(c => c.SortOrder == _currentCategoryOrder - 1);
            if (newCategory is null)
                return;
        }
        else if (key.Contains("ArrowUp"))
        {
            newRow = ExpenseRows.FirstOrDefault(r => r.RowOrder == _currentRowOrder - 1);
        }
        else if (key.Contains("ArrowDown"))
        {
            newRow = ExpenseRows.FirstOrDefault(r => r.RowOrder == _currentRowOrder + 1);
        }

        if (newRow is null || newCategory is null)
            return;

        pendingFocus = (newRow, newCategory);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (pendingFocus is null)
            return;

        if (InputByRowAndCategory.TryGetValue((pendingFocus.Value), out ElementReference input))
        {
            pendingFocus = null;
            await input.FocusAsync();
        }
    }


    [Inject]
    private IExpenseCellRepository Rest_ExpenseCell_Rep { get; set; }
    private Dictionary<(ExpenseRow row, ExpenseCategory category), decimal?> InputDictionayByValue = new();
    private string ErrorMessage;

    private async Task SaveExpenseCell(ExpenseRow row, ExpenseCategory category)
    {
        ErrorMessage = "";

        (ExpenseRow _row, ExpenseCategory _cat) key =(row, category);
        InputDictionayByValue.TryGetValue(key, out decimal? amount);
        if (amount is null) return;

        ExpenseCell cell = new ExpenseCell
        {
            Id = Guid.NewGuid(),
            CategoryId = category.Id,
            RowId = row.Id,
            Date = DateTime.Now,
            Amount = amount.Value
        };
        (bool status, string message) = await Rest_ExpenseCell_Rep.Save(cell);
        if (status is false)
            ErrorMessage = message;
    }
    // Todo: Why Do we use () in  @bind:after="() => SaveExpenseCell(row, category)"
    #endregion
}