namespace ShoeStore.Services
{
    public static class PriceCalculator
    {
        private const decimal DiscountRate = 0.25m;

        public static DateTime GetPreviousMonthStart(DateTime calculationDate)
        {
            DateTime currentMonthStart = new DateTime(calculationDate.Year, calculationDate.Month, 1);
            return currentMonthStart.AddMonths(-1);
        }

        public static decimal GetPrice(decimal basePrice, bool hasOrdersInPreviousMonth)
        {
            if (hasOrdersInPreviousMonth)
            {
                return basePrice;
            }
            return Math.Round(basePrice * (1 - DiscountRate), 2, MidpointRounding.AwayFromZero);
        }
    }
}
