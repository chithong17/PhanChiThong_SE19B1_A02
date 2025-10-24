using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Interfaces
{
    public interface IReportService
    {
        List<BookingReservation> GetAllBookings();
        List<BookingReservation> GetBookingsByDate(DateTime start, DateTime end);
    }
}
