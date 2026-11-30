using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Entities
{
    public class clsReservationGuestDetailsDTO
    {
        public int GuestIDNoMembership { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public clsCountryDTO Country { get; set; }

        //This constructor is for add new mode
        public clsReservationGuestDetailsDTO(int GuestIDNoMembership, string FirstName, string LastName, string Email, string Address
            , clsCountryDTO Country)
        {
            this.GuestIDNoMembership = GuestIDNoMembership;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Address = Address;
            this.Country = Country;
        }
    }

}
