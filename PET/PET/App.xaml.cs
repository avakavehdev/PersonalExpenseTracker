using Microsoft.EntityFrameworkCore;
using PET_API.EFRepository;
using PET_Data;
using PET_Data.Interface;
using PET_Data.Repository.EFRepository;
using PET_Data.Repository.RestRepository;
using PET_Data.RestRepository;
using System.Windows;

namespace PET_WPF
{
    public partial class App : Application
    {
        public static IExpenseRepository Rest_Server_ExpenseRepository { get; set; } = null!;
        public static IExpenseRepository EF_Local_ExpenseRepository { get; set; } = null!;

        public static IMonthDescriptionRepository Rest_Server_MonthDesRepo { get; set; } = null!;
        public static IMonthDescriptionRepository EF_Local_MonthDesRepo { get; set; } = null!;

        public static IIncomeSourceRepository Rest_Server_IncomeSourceRepo { get; set; } = null!;
        public static IIncomeSourceRepository EF_Local_IncomeSourceRepo { get; set; } = null!;

        public static IIncomeEntryRepository Rest_Server_IncomeEntryRepo { get; set; } = null!;
        public static IIncomeEntryRepository EF_Local_IncomeEntryRepo { get; set; } = null!;

        public App()
        {
            DbContextOptionsBuilder<PET_DbContext> builder =
                new DbContextOptionsBuilder<PET_DbContext>();

            builder.UseSqlServer(Configs.ConnectionString);

            PET_DbContext context = new PET_DbContext(builder.Options);

            EF_Local_ExpenseRepository = new EFExpenseRepository(context);  //Dade ha ro az DB e local mikhune
            Rest_Server_ExpenseRepository = new RestExpenseRepository();  //darkhast mide be IIS (DB e tu server)

            EF_Local_MonthDesRepo = new EFMonthDescriptionRepository(context);
            Rest_Server_MonthDesRepo = new RestMonthDescriptionRepository();

            EF_Local_IncomeSourceRepo = new EFIncomeSourceRepository(context);
            Rest_Server_IncomeSourceRepo = new RestIncomeSourceRepository();

            EF_Local_IncomeEntryRepo = new EFIncomeEntryRepository(context);
            Rest_Server_IncomeEntryRepo = new RestIncomeEntryRepository();
        }
    }
}
// Dar ye proje mamuli gher'o'fer'haye Context(...DbContextOptionsBuilder...) tu program.cs anjam mishe
// vali WPF program.cs nadare ==> App.xaml dare