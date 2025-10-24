using BusinessLogicLayer.Implementations;
using BusinessLogicLayer.Interfaces;
using DataAccessLayer.Implementations;
using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhanChiThongWPF.Infrastructure
{
    public static class ServiceRegistry
    {
        public static ICustomerRepository CustomerRepository { get; private set; }
        public static IRoomRepository RoomRepository { get; private set; }
        public static IRoomTypeRepository RoomTypeRepository { get; private set; }
        public static IBookingRepository BookingRepository { get; private set; }

        public static IAuthService AuthService { get; private set; }
        public static ICustomerService CustomerService { get; private set; }
        public static IRoomService RoomService { get; private set; }
        public static IReportService ReportService { get; private set; }
        public static IBookingService BookingService { get; private set; }

        public static void Configure()
        {
            CustomerRepository = new CustomerRepository();
            RoomRepository = new RoomRepository();
            RoomTypeRepository = new RoomTypeRepository();
            BookingRepository = new BookingRepository();

            AuthService = new AuthService(CustomerRepository);
            CustomerService = new CustomerService(CustomerRepository);
            RoomService = new RoomService(RoomRepository);
            ReportService = new ReportService(BookingRepository);
            BookingService = new BookingService(BookingRepository);
        }
    }
}
