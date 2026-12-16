using PET_Data.Models;
using System.Windows;
using System.Windows.Input;

namespace PET_WPF.IncomeSourcePages
{
    public class IncomeSourceDetail_ViewModel
    {
        public event EventHandler PageClosed;

		private IncomeSource incomeSource;

		public IncomeSource IncomeSource
        {
			get { return incomeSource; }
			set { incomeSource = value; }
		}

		public ICommand Save_Command { get; set; }

        public IncomeSourceDetail_ViewModel()
        {
            IncomeSource = new IncomeSource();
            Save_Command = new RelayCommand(async _ => await SaveIncomeSource());
        }

        public async Task SaveIncomeSource()
        {
           (bool saveStatus, string message)= await App.Rest_Server_IncomeSourceRepo.Save(incomeSource);

            if (saveStatus == false)
                MessageBox.Show(message, "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
            else
                PageClosed.Invoke(this, new EventArgs());  //be harki gush mide khabar bede.
        }
    }
}
