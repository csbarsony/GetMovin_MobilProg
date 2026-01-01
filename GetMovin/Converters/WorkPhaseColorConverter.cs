using System.Globalization;

namespace GetMovin.Converters
{
    public class WorkPhaseColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isWorkPhase && isWorkPhase)
            {
                return Color.FromArgb("#6200EE"); // Lila - edzés
            }
            return Color.FromArgb("#03DAC6"); // Cián - pihenő
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}