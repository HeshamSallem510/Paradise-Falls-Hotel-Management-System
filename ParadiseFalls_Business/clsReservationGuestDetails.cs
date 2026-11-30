using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Business
{
    public class clsReservationGuestDetails
    {
        public int GuestIDNoMembership { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public clsCountry Country { get; set; }

        //This constructor is for add new mode
        public clsReservationGuestDetails() 
        {
            GuestIDNoMembership = -1;
            FirstName = "";
            LastName = "";
            Email = "";
            Address = "";
            Country = new clsCountry();
        }
        //This constructor is for find mode
        public clsReservationGuestDetails(clsReservationGuestDetailsDTO ReservationGuestDetailsDTO)
        {
            GuestIDNoMembership = ReservationGuestDetailsDTO.GuestIDNoMembership;
            FirstName = ReservationGuestDetailsDTO.FirstName;
            LastName = ReservationGuestDetailsDTO.LastName;
            Email = ReservationGuestDetailsDTO.Email;
            Address = ReservationGuestDetailsDTO.Address;
            Country = new clsCountry(ReservationGuestDetailsDTO.Country);
        }
    }
}
