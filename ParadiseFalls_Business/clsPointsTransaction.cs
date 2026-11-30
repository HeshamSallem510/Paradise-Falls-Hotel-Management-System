using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParadiseFalls_Business
{
    public class clsPointsTransaction : clsReservationTransaction
    {
        public int PointsTransactionID {  get; set; }
        public int TotalPointsBefore {  get; set; }
        public int TotalPointsAfter { get; set; }
        public string AdditionalNotes { get; set; }
    }
}
