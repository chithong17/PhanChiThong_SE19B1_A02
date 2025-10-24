using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PhanChiThongWPF.Infrastructure.Converters
{
    public class RoomStatusToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return "N/A";

            // Nếu là byte bình thường
            if (value is byte status)
            {
                return status == 1 ? "Active" : "Deleted";
            }

            // Nếu là nullable byte (byte?)
            if (value is byte?)
            {
                byte? nullableStatus = (byte?)value;
                if (nullableStatus.HasValue)
                {
                    return nullableStatus.Value == 1 ? "Active" : "Deleted";
                }
            }

            return "N/A";
        }



        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
