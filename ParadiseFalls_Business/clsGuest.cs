using ParadiseFalls_Business.Mappers;
using System.Linq.Expressions;
using static System.Net.Mime.MediaTypeNames;

namespace ParadiseFalls_Business
{
    public class clsGuest : clsPerson
    {
        private static readonly Random _random = new Random();
        public int GuestID { get; set; }
        public string LoyaltyNumber { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int TotalPoints { get; set; }
        public clsMembership Membership { get; set; }

        //This constructor is for add new mode.

        public clsGuest() 
        {
            GuestID = -1;
            LoyaltyNumber = "";
            EnrollmentDate = DateTime.Now;
            TotalPoints = 0;
            Membership = new clsMembership();
        }
        // This constructor is for find mode
        public clsGuest(clsGuestDTO GuestDTO) :
        base(GuestDTO.FirstName, GuestDTO.LastName, GuestDTO.Email, GuestDTO.Country, GuestDTO.CreationModificationInfo,
        GuestDTO.PhoneNumbers, GuestDTO.Address, GuestDTO.PersonID)
        {
            GuestID = GuestDTO.GuestID;
            LoyaltyNumber = GuestDTO.LoyaltyNumber;
            EnrollmentDate = GuestDTO.EnrollmentDate;
            TotalPoints = GuestDTO.TotalPoints;
            Membership = new clsMembership(GuestDTO.Membership);
        }

        private async Task<bool> _AddNewGuestAsync()
        {
            clsGuestDTO GuestDTO = clsGuestMapperBusiness.ToDTO(this);
            if (await clsGuestDataAccess.AddNewAsync(GuestDTO))
            {
                this.PersonID = GuestDTO.PersonID;
                this.GuestID = GuestDTO.GuestID;
                this.Membership.MembershipID = GuestDTO.Membership.MembershipID;

                if (GuestDTO.PhoneNumbers != null && GuestDTO.PhoneNumbers.Count > 0)
                {
                    await clsPhoneNumber.AddPhoneNumbersAsync(this, GuestDTO.PhoneNumbers);
                }
                return true;
            }
            return false;
        }

        public static async Task<clsGuest> FindByLoyaltyNumberAsync(string LoyaltyNumber)
        {
            clsGuestDTO GuestDTO = await clsGuestDataAccess.FindByLoyaltyNumberAsync(LoyaltyNumber);
            if (GuestDTO != null)
            {
                return new clsGuest(GuestDTO);
            }
            return null;
        }

        public static async Task<clsGuest> FindByEmailAsync(string Email)
        {
            clsGuestDTO GuestDTO = await clsGuestDataAccess.FindByEmailAsync(Email);
            if (GuestDTO != null)
            {
                return new clsGuest(GuestDTO);
            }
            return null;
        }

        public static async Task<clsGuest> FindByGuestIDAsync(int GuestID)
        {
            clsGuestDTO GuestDTO = await clsGuestDataAccess.FindByGuestIDAsync(GuestID);
            if (GuestDTO != null)
            {
                return new clsGuest(GuestDTO);
            }
            return null;
        }

        private async Task<bool> _UpdateGuestAsync()
        {
            clsGuestDTO GuestDTO = clsGuestMapperBusiness.ToDTO(this);
            if (await clsGuestDataAccess.UpdateAsync(GuestDTO))
            {
                if (GuestDTO.PhoneNumbers != null && GuestDTO.PhoneNumbers.Count > 0)
                {
                    await clsPhoneNumber.UpdatePhoneNumbersAsync(this, GuestDTO.PhoneNumbers);
                }
                return true;
            }
            return false;
        }

        public static async Task<bool> DeleteAsync(int GuestID)
        {
            return await clsGuestDataAccess.DeleteAsync(GuestID);
        }


        public async Task<bool> SaveAsync()
        {
            
            switch (Mode)
            {
                case enMode.AddNew:
                    do
                    {
                        this.LoyaltyNumber = GenerateGuestLoyaltyNumber();

                    } while (await IsLoyaltyNumberExist());
                    if (await _AddNewGuestAsync())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return await _UpdateGuestAsync();
            }
            return false;
        }

        private static string GenerateGuestLoyaltyNumber()
        {
            // Generates a number between 100000000 and 999999999 (9 digits)
            int restofloyaltynumber = _random.Next(100_000_000, 1_000_000_000);

            return "2" + restofloyaltynumber.ToString();
        }

        private async Task<bool> IsLoyaltyNumberExist()
        {
            return await clsGuestDataAccess.IsLoyaltyNumberExist(this.LoyaltyNumber);
        }
    }
}
