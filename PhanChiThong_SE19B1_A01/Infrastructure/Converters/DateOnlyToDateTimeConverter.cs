using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PhanChiThongWPF.Infrastructure.Converters
{
    public class DateOnlyToDateTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return null;

            // Nếu là DateOnly
            if (value is DateOnly date)
                return date.ToDateTime(TimeOnly.MinValue);

            // Nếu là Nullable<DateOnly>
            var nullableDate = value as DateOnly?;
            if (nullableDate.HasValue)
                return nullableDate.Value.ToDateTime(TimeOnly.MinValue);

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return null;

            // Nếu là DateTime
            if (value is DateTime dateTime)
                return DateOnly.FromDateTime(dateTime);

            // Nếu là Nullable<DateTime>
            var nullableDateTime = value as DateTime?;
            if (nullableDateTime.HasValue)
                return DateOnly.FromDateTime(nullableDateTime.Value);

            return null;
        }
    }
}
