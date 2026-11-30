namespace ParadiseFalls_Business.Rates
{
    public class clsRate
    {
        public enum enRateType
        {
            BestAvailable,
            Membership,
            Points
        }

        public decimal Rate { get; set; }
        //This represents the date of the rate
        public DateTime CheckInDate { get; set; }
        public enRateType RateType { get; set; }

    }
}
