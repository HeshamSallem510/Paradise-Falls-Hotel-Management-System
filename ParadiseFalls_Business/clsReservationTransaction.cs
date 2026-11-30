using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Business
{
    public class clsReservationTransaction
    {
        public enum enTransactionType { MoneyPayment = 1, Refund = 2, PointsPayment = 3, PointsRefund = 4 };
        public int TransactionID { get; set; }
        public int ReservationID { get; set; }
        //we get it from DB for UI showing
        public string ReservationNumber { get; set; }
        public enTransactionType TransactionType { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public int CreatedByUserID { get; set; }

        
    }
}
