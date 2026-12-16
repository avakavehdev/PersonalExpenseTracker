using PET_Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace PET_WPF.Shared
{
    public abstract class BaseViewModel : INotifyPropertyChanged  // todo: Wiederhollung: Du kannst von ihr erben, aber kein Objekt direkt aus ihr erstellen.
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void NotifyUI([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
