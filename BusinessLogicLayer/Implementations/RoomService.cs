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
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _repo;

        public RoomService(IRoomRepository repo)
        {
            _repo = repo;
        }

        public List<RoomInformation> GetAll() => _repo.GetAll();

        public RoomInformation GetById(int id) => _repo.GetById(id);

        public void Add(RoomInformation r)
        {
            if (string.IsNullOrWhiteSpace(r.RoomNumber))
                throw new Exception("Room number cannot be empty.");
            if (r.RoomPricePerDay <= 0)
                throw new Exception("Price must be greater than zero.");
            _repo.Add(r);
        }

        public void Update(RoomInformation r)
        {
            if (r.RoomId <= 0)
                throw new Exception("Invalid Room ID.");
            _repo.Update(r);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid Room ID.");
            _repo.Delete(id);
        }

        public List<RoomInformation> Search(string keyword) => _repo.Search(keyword);
    }
}
