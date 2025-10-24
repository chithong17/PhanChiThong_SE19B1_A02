using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IBookingRepository
    {
        List<BookingReservation> GetAll();
        BookingReservation GetById(int id);
        void Add(BookingReservation b);
        void Update(BookingReservation b);
        void Delete(int id);
        List<BookingReservation> FilterByDate(DateTime start, DateTime end);

        void Cancel(int id);
    }
}
