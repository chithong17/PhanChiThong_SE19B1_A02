using BusinessLogicLayer.Interfaces;
using BusinessObjects.Models;
using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Implementations
{
    public class ReportService : IReportService
    {
        private readonly IBookingRepository _repo;

        public ReportService(IBookingRepository repo)
        {
            _repo = repo;
        }

        public List<BookingReservation> GetBookingsByDate(DateTime start, DateTime end)
        {
            if (end < start)
                throw new ArgumentException("End date must be after start date.");

            return _repo.FilterByDate(start, end);
        }

        public List<BookingReservation> GetAllBookings()
        {
            return _repo.GetAll();
        }
    }
}
