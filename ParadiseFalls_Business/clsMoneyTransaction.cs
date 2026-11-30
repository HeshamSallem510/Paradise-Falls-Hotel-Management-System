using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Business
{
    public class clsMoneyTransaction : clsReservationTransaction
    {
        public enum enMethod { CreditCard = 1};
        public int PaymentID { get; set; }
        public enMethod Method { get; set; }
        public string Last4Digits { get; set; }
        public string TransactionReference { get; set; }
    }
}
