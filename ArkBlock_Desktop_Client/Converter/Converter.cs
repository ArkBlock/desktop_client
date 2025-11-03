using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.UI;

namespace ArkBlocks.Converters
{
    public class BoolToErrorConverter : IValueConverter
    {
        private SolidColorBrush errorBrush = new SolidColorBrush(Color.FromArgb(255, 211, 47, 47));
        private SolidColorBrush transparentBrush = new SolidColorBrush(Colors.Transparent);
        private Thickness errorThickness = new Thickness(2);
        private Thickness defaultThickness = new Thickness(1);

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool isError = value is bool b && b;
            string param = parameter as string;

            if (param == "brush")
                return isError ? errorBrush : transparentBrush;
            else if (param == "thickness")
                return isError ? errorThickness : defaultThickness;
            else
                return isError ? errorBrush : transparentBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value is bool b && b ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            return value is Visibility v && v == Visibility.Visible;
        }
    }


}
