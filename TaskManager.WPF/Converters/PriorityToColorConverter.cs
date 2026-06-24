using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using TaskManager.Core.Models;

namespace TaskManager.WPF.Converters
{
    public class PriorityToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TaskPriority priority)
            {
                switch (priority)
                {
                    case TaskPriority.Низкий: return new SolidColorBrush(Colors.Green);
                    case TaskPriority.Средний: return new SolidColorBrush(Colors.Orange);
                    case TaskPriority.Высокий: return new SolidColorBrush(Colors.Red);
                    default: return new SolidColorBrush(Colors.Gray);
                }
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}