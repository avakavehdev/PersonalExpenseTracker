using System.Windows;

namespace PET_WPF.IncomeSourcePages
{
    /// <summary>
    /// Interaction logic for IncomeSourceDetailWindow.xaml
    /// </summary>
    public partial class IncomeSourceDetailWindow : Window
    {
        public IncomeSourceDetailWindow()
        {
            InitializeComponent();
            IncomeSourceDetail_ViewModel vm = this.DataContext as IncomeSourceDetail_ViewModel;
            vm.PageClosed += Vm_PageClosed;
        }

        private void Vm_PageClosed(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
