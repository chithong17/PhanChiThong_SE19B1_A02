using BusinessLogicLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PhanChiThongWPF.Infrastructure.Converters
{
    public class CustomerIdToNameConverter : IValueConverter
    {
        private readonly ICustomerService _customerService;

        public CustomerIdToNameConverter()
        {
            _customerService = ServiceRegistry.CustomerService;
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int customerId && _customerService != null)
            {
                var customer = _customerService.GetById(customerId);

                return customer?.CustomerFullName ?? $"ID: {customerId} (Not Found)";
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
