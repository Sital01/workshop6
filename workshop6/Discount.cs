using System;

namespace Workshop6
{
    internal class Discount
    {
        public delegate double DiscountStrategy(double price);

        public static double FestivalDiscount(double price) => price * 0.8;
        public static double SeasonalDiscount(double price) => price * 0.9;
        public static double NoDiscount(double price) => price;

        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy) => strategy(originalPrice);
    }
}
