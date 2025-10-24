using BusinessObjects.Models;
using DataAccessLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Implementations
{
    public class BookingRepository : IBookingRepository
    {
        public List<BookingReservation> GetAll()
        {
            using var context = new FuminiHotelManagementContext();
            return context.BookingReservations
                          .AsNoTracking()
                          .Include(b => b.Customer)
                          .Include(b => b.BookingDetails)
                              .ThenInclude(d => d.Room)
                              .ThenInclude(r => r.RoomType)
                          .ToList();
        }

        public BookingReservation GetById(int id)
        {
            using var context = new FuminiHotelManagementContext();
            return context.BookingReservations
                          .Include(b => b.Customer)
                          .Include(b => b.BookingDetails)
                              .ThenInclude(d => d.Room)
                          .FirstOrDefault(b => b.BookingReservationId == id);
        }

        public void Add(BookingReservation b)
        {
            using var context = new FuminiHotelManagementContext();
            context.BookingReservations.Add(b);
            context.SaveChanges();
        }

        public void Update(BookingReservation b)
        {
            using var context = new FuminiHotelManagementContext();
            context.BookingReservations.Update(b);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new FuminiHotelManagementContext();
            var booking = context.BookingReservations
                                 .Include(b => b.BookingDetails)
                                 .FirstOrDefault(b => b.BookingReservationId == id);

            if (booking != null)
            {
                context.BookingDetails.RemoveRange(booking.BookingDetails);
                context.BookingReservations.Remove(booking);
                context.SaveChanges();
            }
        }

        public List<BookingReservation> FilterByDate(DateTime start, DateTime end)
        {
            using var context = new FuminiHotelManagementContext();

            DateOnly startDate = DateOnly.FromDateTime(start);
            DateOnly endDate = DateOnly.FromDateTime(end);

            return context.BookingReservations
                .AsNoTracking()
                .Include(b => b.Customer)
                .Include(b => b.BookingDetails)
                    .ThenInclude(d => d.Room)
                    .ThenInclude(r => r.RoomType)
                .Where(b => b.BookingDate >= startDate && b.BookingDate <= endDate)
                .ToList();
        }


        public void Cancel(int id)
        {
            using var context = new FuminiHotelManagementContext();
            var booking = context.BookingReservations.Find(id);
            if (booking != null)
            {
                booking.BookingStatus = 0; 
                context.SaveChanges();
            }
        }
    }
}
