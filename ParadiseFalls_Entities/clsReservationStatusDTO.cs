using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Entities
{
    public class clsReservationStatusDTO
    {
        public enum enStatusID { Confirmed = 1, CheckedIn = 2, CheckedOut = 3, Cancelled = 4, NoShow = 5 }
        public enStatusID StatusID { get; set; }


        
        public clsReservationStatusDTO(enStatusID StatusID) 
        {
            this.StatusID = enStatusID.Confirmed;
        }
    }
}
