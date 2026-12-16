using PET_Core.Utilities;
using PET_Data.DataTransferObjects;
using PET_Data.Models;
using PET_WPF.Shared;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace PET_WPF.IncomeEntries
{
    // An async Task method can exist in a ViewModel,
    // but a constructor cannot be async and therefore cannot use await.
    public class IncomeEntryDetail_ViewModel : BaseViewModel
    {
        public event EventHandler PageClosed;

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                NotifyUI();
            }
        }

        public ICommand LoadData_Command { get; set; }
        public ICommand Save_Command { get; set; }
        public List<MonthItem> Months { get; set; }
		public List<int> Years { get; set; }

		private ObservableCollection<IncomeSource> sources;
		public ObservableCollection<IncomeSource> Sources
		{
			get { return sources; }
			set { sources = value; }
		}

        private IncomeEntry _incomeEntry;
        public IncomeEntry IncomeEntry
        {
            get => _incomeEntry;
            set
            {
                _incomeEntry = value;
                NotifyUI();
            }
        }

        private int selectedYear = DateTime.Today.Year;

        public int SelectedYear
        {
            get { return selectedYear; }
            set { selectedYear = value;
                NotifyUI();
            }
        } 

        private int selectedMonth = DateTime.Today.Month;

        public int SelectedMonth
        {
            get { return selectedMonth; }
            set { selectedMonth = value;
                NotifyUI();
            }
        }

        public IncomeEntryDetail_ViewModel()
        {
            IncomeEntry = new IncomeEntry();
            LoadData_Command = new RelayCommand(async _ => await LoadIncomeSources());
            Save_Command = new RelayCommand(async _ => await SaveIncomeEntry());
            Sources = new ObservableCollection<IncomeSource>();
            Months = DateHelper.MonthItems;
            Years = DateHelper.Years;
        }

        public async Task SaveIncomeEntry()
        {
            IncomeEntry.ReferenceMonth = new DateTime(selectedYear, selectedMonth, 1);

            var res = await App.Rest_Server_IncomeEntryRepo.SaveAsync(IncomeEntry);

            if(res.Item1 == false)
            {
                MessageBox.Show(res.Item2,"Error!",MessageBoxButton.OK,MessageBoxImage.Error);
            }
           
            IncomeEntry = new IncomeEntry();
            PageClosed?.Invoke(this, EventArgs.Empty);
        }

        public async Task LoadIncomeSources()
        {
            List<IncomeSource> incomeSources = await App.Rest_Server_IncomeSourceRepo.GetAsync();

            incomeSources.ForEach(item =>
                {
                    Sources.Add(item);
                });
        }
    }
}
// Todo: schedule chatgpt
// Todo: add currency setting