using PET_Data.DataTransferObjects;
using System.Globalization;

namespace PET_Core.Utilities
{
    public static class DateHelper
    {
        // Provides the list of months whenever MonthItems is accessed.
        public static List<MonthItem> Months => GenerateMonthItems();  // Just Get
        public static List<int> Years => GenerateYears();  // Just Get

        private static List<int> GenerateYears()
        {
            // Years: 10 years back to 5 years ahead
            int currentYear = DateTime.Today.Year;

            return Enumerable.Range(currentYear - 10, 16)
                .Reverse()   // Newest first
                .ToList();
        }

        private static List<MonthItem> GenerateMonthItems()
        {
            // Gets the month names based on the current system culture.
            // Example: January, February, ... for English culture.
            string[] names = CultureInfo.CurrentCulture.DateTimeFormat.MonthNames;

            // Generates numbers from 1 to 12 and converts each number
            // into a MonthItem containing the month number and its name.
            List<MonthItem> months = Enumerable.Range(1, 12)
                .Select(m => new MonthItem
                {
                    Number = m,
                    Name = names[m - 1]
                })
                .ToList();

            // Returns the completed list of months.
            return months;
        }
    }
}