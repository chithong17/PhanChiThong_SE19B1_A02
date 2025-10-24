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
    public class RoomRepository : IRoomRepository
    {
        public List<RoomInformation> GetAll()
        {
            using var context = new FuminiHotelManagementContext();
            return context.RoomInformations
                          .Include(r => r.RoomType)
                          .ToList();
        }

        public RoomInformation GetById(int id)
        {
            using var context = new FuminiHotelManagementContext();
            return context.RoomInformations
                          .Include(r => r.RoomType)
                          .FirstOrDefault(r => r.RoomId == id);
        }

        public void Add(RoomInformation r)
        {
            using var context = new FuminiHotelManagementContext();
            context.RoomInformations.Add(r);
            context.SaveChanges();
        }

        public void Update(RoomInformation r)
        {
            using var context = new FuminiHotelManagementContext();
            context.RoomInformations.Update(r);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new FuminiHotelManagementContext();
            var room = context.RoomInformations.Find(id);
            if (room != null)
            {
                context.RoomInformations.Remove(room);
                context.SaveChanges();
            }
        }

        public List<RoomInformation> Search(string keyword)
        {
            using var context = new FuminiHotelManagementContext();
            keyword = keyword?.Trim() ?? string.Empty;
            return context.RoomInformations
                          .Include(r => r.RoomType)
                          .Where(r =>
                              r.RoomNumber.Contains(keyword) ||
                              r.RoomDetailDescription.Contains(keyword) ||
                              r.RoomType.RoomTypeName.Contains(keyword))
                          .ToList();
        }
    }
}
