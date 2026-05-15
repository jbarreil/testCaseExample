using System;

namespace testCaseExample
{
    public static class CalculateDiscount
    {
        public static double Calculate(double price, int discount)
        {
            if (discount < 1 || discount > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(discount), "Discount must be between 1 and 100.");
            }

            double discountAmount = price * (discount / 100.0);
            return price - discountAmount;
        }
    }
}