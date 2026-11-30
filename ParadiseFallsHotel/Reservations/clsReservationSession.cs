using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls.Reservations
{
    internal class clsReservationSession
    {
        public List<clsRequestedRoom> RequestedRooms { get; set; } = new List<clsRequestedRoom>();

        public decimal TotalPrice
        {
            get
            {
                return RequestedRooms.Sum(Room => Room.SelectedRates.Sum(Rates => Rates.Rate));
            }
        }

        public bool IsComplete
        {
            get
            {
                return RequestedRooms.All(r => r.SelectedRoom != null);
            }
        }

        public int AllAdults
        {
            get
            {
                return RequestedRooms.Sum(r => r.Adults);
            }
        }

        public int AllChildren
        {
            get
            {
                return RequestedRooms.Sum(r => r.Children);
            }
        }

        public clsRequestedRoom GetNextUnassignedRoom()
        {
            return RequestedRooms.FirstOrDefault(r => r.SelectedRoom == null);
        }

        public clsRequestedRoom GetLastAssignedRoom()
        {
            return RequestedRooms.LastOrDefault(r => r.SelectedRoom != null);
        }
    }
}
