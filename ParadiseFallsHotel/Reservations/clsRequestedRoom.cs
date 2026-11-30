using ParadiseFalls.Reservations.Controls;
using ParadiseFalls_Business.Rates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls.Reservations
{
    internal class clsRequestedRoom
    {
        public clsRequestedRoom(byte Adults, byte Children) 
        {
            this.Adults = Adults;
            this.Children = Children;
            this.Occupancy = Adults + Children;
        }
        public byte Adults { get; set; }
        public byte Children { get; set; }
        public int Occupancy { get; set; }
        public ctrlRoom SelectedRoom { get; set; }
        //Represents selected rate, whether it is best available rate, membership rate, etc.
        public List<clsRate> SelectedRates { get; set; } = new List<clsRate>();
    }
}
