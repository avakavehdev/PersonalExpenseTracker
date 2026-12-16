namespace PET_Data.DataTransferObjects
{
    // Represents one month in the ComboBox
    public class MonthItem
    {
        // Month number: 1-12
        public int Number { get; init; }

        // Month name: January, February, ...
        public string Name { get; init; } = string.Empty;

        // Show the month name in the ComboBox
        public override string ToString() => Name;
    }
}