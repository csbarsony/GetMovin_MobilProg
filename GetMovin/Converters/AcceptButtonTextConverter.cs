using System.Globalization;

namespace GetMovin.Converters
{
    public class AcceptButtonTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool isAccepted && isAccepted ? "✓ Elfogadva" : "Elfogad";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
