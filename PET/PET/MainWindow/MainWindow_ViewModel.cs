using PET_Core.Utilities;
using PET_Data.DataTransferObjects;
using PET_Data.Models;
using PET_WPF.IncomeEntries;
using PET_WPF.IncomeSourcePages;
using PET_WPF.RemovableExpense;
using PET_WPF.Shared;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// DataContext connects the UI to the ViewModel and tells WPF where Binding values should come from.

namespace PET_WPF.MainWindow
{
    public class MainWindow_ViewModel : BaseViewModel
    {
        private ObservableCollection<ExpenseRow> ui_expenseEntries;
        public ObservableCollection<ExpenseRow> UI_ExpenseEntries
        {
            get { return ui_expenseEntries; }
            set { ui_expenseEntries = value; }
        }

        private ObservableCollection<ExpenseRow> ui_expenseTotals;
        public ObservableCollection<ExpenseRow> UI_ExpenseTotals
        {
            get { return ui_expenseTotals; }
            set { ui_expenseTotals = value; }
        }

        private MonthDescription? ui_monthDescription;
        public MonthDescription? UI_MonthDescription
        {
            get => ui_monthDescription;
            set
            {
                ui_monthDescription = value;
                NotifyUI();
            }
        }

        public List<MonthItem> UI_MonthItems => DateHelper.MonthItems;

        private int ui_selectedMonth = DateTime.Today.Month;
        public int UI_SelectedMonth
        {
            get => ui_selectedMonth;
            set
            {
                if (ui_selectedMonth == value)
                    return;

                ui_selectedMonth = value;

                UpdateSelectedDate();

                NotifyUI();
            }
        }

        public List<int> UI_Years => DateHelper.Years;

        private int ui_selectedYear = DateTime.Today.Year;
        public int UI_SelectedYear
        {
            get => ui_selectedYear;
            set
            {
                if (ui_selectedYear == value)
                    return;

                ui_selectedYear = value;

                UpdateSelectedDate();

                NotifyUI();
            }
        }

        private DateTime ui_selectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        public DateTime UI_SelectedDate
        {
            get => ui_selectedDate;
            set
            {
                if (ui_selectedDate == value)
                    return;

                ui_selectedDate = value;
            }
        }

        private ObservableCollection<IncomeEntry> incomeEntries;
        public ObservableCollection<IncomeEntry> IncomeEntries
        {
            get { return incomeEntries; }
            set { incomeEntries = value; }
        }

        private decimal totalIncome;
        public decimal TotalIncome
        {
            get { return totalIncome; }
            set { totalIncome = value;
                NotifyUI();
                NotifyUI(nameof(Saving));
            }
        }

        private decimal totalExpense;
        public decimal TotalExpense
        {
            get { return totalExpense; }
            set { totalExpense = value;
                NotifyUI();
                NotifyUI(nameof(Saving));
            }
        }

        public decimal Saving
        {
            get { return TotalIncome - TotalExpense; }
        }

        // === Commands ===
        public ICommand AddIncomeSource_Command { get; set; }
        public ICommand DeleteIncome_Command { get; set; }
        public ICommand LoadData_Command { get; set; }
        public ICommand DataGridRowEnter_Command { get; set; }
        public ICommand LostFocus_Command { get; set; }
        public ICommand OpenRemovableExpense_Command { get; set; }
        public ICommand AddIncomeEntry_Command { get; set; }
        public ICommand EditIncome_Command { get; set; }

        public MainWindow_ViewModel()
        {
            ui_expenseEntries = new ObservableCollection<ExpenseRow>();
            ui_expenseTotals = new ObservableCollection<ExpenseRow>();
            IncomeEntries = new ObservableCollection<IncomeEntry>();

            LoadData_Command = new RelayCommand(async _ => await LoadData());
            DataGridRowEnter_Command = new RelayCommand(async eobj => await DataGridRowEnter(eobj));
            LostFocus_Command = new RelayCommand(async _ => await SaveMonthDescriptionOnLostFocus());

            AddIncomeSource_Command = new RelayCommand(_ => OpenIncomeSourceWindows());
            OpenRemovableExpense_Command = new RelayCommand(_ => OpenRemovableExpenseWindow());
            AddIncomeEntry_Command = new RelayCommand(_ => OpenIncomEntryWindow());
            DeleteIncome_Command = new RelayCommand(async incomeRecord => await DeleteIncomRecord(incomeRecord));
            EditIncome_Command = new RelayCommand(async incomeRecord => await EditIncomRecord(incomeRecord));
        }

        private async Task EditIncomRecord(object? incomeRecord)
        {
            IncomeEntry? selectedIncomeRecord = incomeRecord as IncomeEntry;
            if (selectedIncomeRecord == null) return;

            IncomeEntryDetailWindow EditIncomeEntry = new IncomeEntryDetailWindow(selectedIncomeRecord);
            EditIncomeEntry.ShowDialog();
        }

        private async Task DeleteIncomRecord(object? incomeRecord)
        {
            IncomeEntry? selectedIncomeRecord = incomeRecord as IncomeEntry;
            if (selectedIncomeRecord == null) return;

            else
            {
                (bool result, string message) =await App.Rest_Server_IncomeEntryRepo.DeleteAsync(selectedIncomeRecord.Id);

                if(result != true)
                {
                    MessageBox.Show(
                        "We couldn’t delete this income entry. Please try again.",
                        "Delete failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                else
                {
                   await Load_IncomeEntries();
                }
            }
        }

        // Creates a DateTime from the selected month and year
        private void UpdateSelectedDate()
        {
            UI_SelectedDate = new DateTime(UI_SelectedYear, UI_SelectedMonth, 1);
        }

        private void OpenIncomEntryWindow()
        {
            IncomeEntryDetailWindow RecordIncome = new IncomeEntryDetailWindow(UI_SelectedYear, UI_SelectedMonth);
            RecordIncome.ShowDialog();
            LoadData();
        }

        private void OpenRemovableExpenseWindow()
        {
            RemovableExpenseWindow window = new RemovableExpenseWindow();
            window.Show();
        }

        private void OpenIncomeSourceWindows()
        {
            IncomeSourceDetailWindow window = new IncomeSourceDetailWindow();
            window.Show();
        }

        public async Task SaveMonthDescriptionOnLostFocus()
        {
            // Stop saving if MonthDescription has not been loaded or created yet
            if (UI_MonthDescription is null)
                return;

            UI_MonthDescription.Year = UI_SelectedDate.Year;
            UI_MonthDescription.Month = UI_SelectedDate.Month;

            bool result = await App.Rest_Server_MonthDesRepo.SaveUpdate(UI_MonthDescription);

            if (result is false)
            {
                MessageBox.Show("Error!", "error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task LoadData()
        {
            UI_ExpenseEntries.Clear();

            List<ExpenseRow> expenses = await App.Rest_Server_ExpenseRepository.Get(UI_SelectedDate);

            expenses.ForEach(item =>
            {
                UI_ExpenseEntries.Add(item);
            });

            ExpenseRow totals = new ExpenseRow()
            {
                FoodPrice = UI_ExpenseEntries.Sum(item => item.FoodPrice),
                BeveragesPrice = UI_ExpenseEntries.Sum(item => item.BeveragesPrice),
                CoffeeOutPrice = UI_ExpenseEntries.Sum(item => item.CoffeeOutPrice),
                EatingOutPrice = UI_ExpenseEntries.Sum(item => item.EatingOutPrice),
                ClothingPrice = UI_ExpenseEntries.Sum(item => item.ClothingPrice),
                HomePrice = UI_ExpenseEntries.Sum(item => item.HomePrice),
                BooksPrice = UI_ExpenseEntries.Sum(item => item.BooksPrice),
                MissedClassesPrice = UI_ExpenseEntries.Sum(item => item.MissedClassesPrice),
                CoursesPrice = UI_ExpenseEntries.Sum(item => item.CoursesPrice),
                MiscellaneousPrice = UI_ExpenseEntries.Sum(item => item.MiscellaneousPrice),
                FixedExpensesPrice = UI_ExpenseEntries.Sum(item => item.FixedExpensesPrice)
            };

            TotalExpense = totals.Total;

            UI_ExpenseTotals.Clear();
            UI_ExpenseTotals.Add(totals);

            await Load_IncomeEntries();
            await Load_MonthDescription();
        }

        public async Task Load_IncomeEntries()
        {
            List<IncomeEntry> incomeEnties= await App.Rest_Server_IncomeEntryRepo.GetAsync(UI_SelectedYear, UI_SelectedMonth);

            IncomeEntries.Clear();

            incomeEnties.ForEach(item =>
            {
                IncomeEntries.Add(item);
            });

            TotalIncome = IncomeEntries.Sum( a => a.Amount);
        }

        public async Task Load_MonthDescription()
        {
            MonthDescription? server_m = await App.Rest_Server_MonthDesRepo.Get(UI_SelectedDate);

            if (server_m != null)
            {
                // Use the existing record for this month
                UI_MonthDescription = server_m;
            }
            else
            {
                // Create a new record for this month
                UI_MonthDescription = new MonthDescription
                {
                    Year = UI_SelectedDate.Year,
                    Month = UI_SelectedDate.Month
                };
            }
        }

        public async Task DataGridRowEnter(object? eobj)
        {
            DataGridRowEditEndingEventArgs? e = eobj as DataGridRowEditEndingEventArgs;

            if (e is null) return;

            ExpenseRow? expenseEntry = e.Row.Item as ExpenseRow;
            if (expenseEntry is null) return;

            ExpenseRow? existedExpenseInDB = await App.Rest_Server_ExpenseRepository.Find(expenseEntry.Id);

            // New expense
            if (existedExpenseInDB is null)
                expenseEntry.ReferenceMonth = UI_SelectedDate;

            (bool status, string serverMessage) result = await App.Rest_Server_ExpenseRepository.Save(expenseEntry);
            if (result.status == false)
            {
#if DEBUG
                MessageBox.Show(result.serverMessage, "Server has become an Error!", MessageBoxButton.OK, MessageBoxImage.Error);
#else
                MessageBox.Show("Server has become an Error!", "Call Support", MessageBoxButton.OK, MessageBoxImage.Error);
#endif
            }
            //else
            //{
            //    await LoadData();
            //}
        }
    }
}

// TODO: Recalculate Total Expenses when the user clears a cell in the expense grid.