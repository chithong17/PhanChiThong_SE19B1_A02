using BusinessObjects.Models;
using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Implementations
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        public List<RoomType> GetAll()
        {
            using var context = new FuminiHotelManagementContext();
            return context.RoomTypes.ToList();
        }

        public RoomType GetById(int id)
        {
            using var context = new FuminiHotelManagementContext();
            return context.RoomTypes.FirstOrDefault(rt => rt.RoomTypeId == id);
        }

        public void Add(RoomType rt)
        {
            using var context = new FuminiHotelManagementContext();
            context.RoomTypes.Add(rt);
            context.SaveChanges();
        }

        public void Update(RoomType rt)
        {
            using var context = new FuminiHotelManagementContext();
            context.RoomTypes.Update(rt);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new FuminiHotelManagementContext();
            var roomType = context.RoomTypes.FirstOrDefault(rt => rt.RoomTypeId == id);
            if (roomType != null)
            {
                context.RoomTypes.Remove(roomType);
                context.SaveChanges();
            }
        }
    }
}
