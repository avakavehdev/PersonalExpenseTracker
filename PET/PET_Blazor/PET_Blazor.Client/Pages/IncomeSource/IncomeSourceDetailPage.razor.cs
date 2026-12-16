using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PET_Data.Models;
using PET_Data.Repository.RestRepository;

namespace PET_Blazor.Client.Pages.IncomeSource
{
    //todo: Complete isSaving
    public partial class IncomeSourceDetailPage : ComponentBase
    {
        private string errorMessage;
        private PET_Data.Models.IncomeSource incomeSource = new();

        private async Task SaveIncomeSource()
        {
            (bool result, string message) = await restIncomeSourceRepo.Save(incomeSource);
            if (result is false)
                errorMessage = message;
            else
                Navi.NavigateTo("/");
        }
    }
}