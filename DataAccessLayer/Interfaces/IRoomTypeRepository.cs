using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IRoomTypeRepository
    {
        List<RoomType> GetAll();
        RoomType GetById(int id);
        void Add(RoomType rt);
        void Update(RoomType rt);
        void Delete(int id);
    }
}
