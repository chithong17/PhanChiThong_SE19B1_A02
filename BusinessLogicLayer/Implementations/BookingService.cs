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
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public List<BookingReservation> GetAll()
        {
            return _bookingRepository.GetAll();
        }

        public BookingReservation GetById(int id)
        {
            return _bookingRepository.GetById(id);
        }

        public void CreateBooking(BookingReservation booking)
        {
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            if (booking.CustomerId <= 0)
                throw new Exception("CustomerId không hợp lệ.");

            booking.BookingDate = DateOnly.FromDateTime(DateTime.Now);
            _bookingRepository.Add(booking);
        }

        public void UpdateBooking(BookingReservation booking)
        {
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            _bookingRepository.Update(booking);
        }

        public void DeleteBooking(int id)
        {
            _bookingRepository.Delete(id);
        }

        public List<BookingReservation> FilterByDate(DateTime start, DateTime end)
        {
            return _bookingRepository.FilterByDate(start, end);
        }
    }
}
