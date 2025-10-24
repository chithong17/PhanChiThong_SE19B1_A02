using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Interfaces
{
    public interface IRoomService
    {
        List<RoomInformation> GetAll();
        RoomInformation GetById(int id);
        void Add(RoomInformation r);
        void Update(RoomInformation r);
        void Delete(int id);
        List<RoomInformation> Search(string keyword);
    }
}
