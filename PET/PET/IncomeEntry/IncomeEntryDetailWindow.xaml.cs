using PET_Data.Models;
using System.Windows;

namespace PET_WPF.IncomeEntries
{
    /// <summary>
    /// Interaction logic for IncomeEntry_EditWindow.xaml
    /// </summary>
    public partial class IncomeEntryDetailWindow : Window
    {
        public IncomeEntryDetailWindow(int initialYear, int initialMonth)
        {
            InitializeComponent();

            IncomeEntryDetail_ViewModel? vm = this.DataContext as IncomeEntryDetail_ViewModel;
            vm.Title = "Record Income";
            vm.SelectedYear= initialYear;
            vm.SelectedMonth= initialMonth;

            vm.PageClosed += CloseThePage;
        }

        public IncomeEntryDetailWindow(IncomeEntry incomeEntry)
        {
            InitializeComponent();

            IncomeEntryDetail_ViewModel? vm = this.DataContext as IncomeEntryDetail_ViewModel;
            vm.Title = "Edit Income Entry";
            vm.IncomeEntry = incomeEntry;
            vm.SelectedYear = incomeEntry.ReferenceMonth.Year;
            vm.SelectedMonth = incomeEntry.ReferenceMonth.Month;

            vm.PageClosed += CloseThePage;
        }

        private void CloseThePage(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
