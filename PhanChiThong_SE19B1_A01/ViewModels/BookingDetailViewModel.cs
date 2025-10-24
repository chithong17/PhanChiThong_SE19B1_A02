using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhanChiThongWPF.ViewModels
{
    public class BookingDetailViewModel : BaseViewModel
    {
        public RoomInformation Room { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int NumberOfDays => (int)(EndDate - StartDate).TotalDays;
        public decimal PricePerDay => Room.RoomPricePerDay ?? 0m;

        private decimal _totalAmount;
        public decimal TotalAmount
        {
            get => _totalAmount;
            set
            {
                _totalAmount = value;
                OnPropertyChanged(nameof(TotalAmount));
            }
        }
    }
}
