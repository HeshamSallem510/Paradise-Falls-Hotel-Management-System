using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Business
{
    public class clsReservationStatus
    {
        public enum enStatusID { Confirmed = 1, CheckedIn = 2, CheckedOut = 3, Cancelled = 4, NoShow = 5 }
        public enStatusID StatusID {  get; set; }


        //This constructor is for add new mode
        public clsReservationStatus()
        {
            StatusID = enStatusID.Confirmed;
        }
        //This constructor is for find mode
        public clsReservationStatus(clsReservationStatusDTO ReservationStatusDTO)
        {
            this.StatusID = (enStatusID)ReservationStatusDTO.StatusID;
        }
    }
}
