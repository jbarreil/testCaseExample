using System;
using NUnit.Framework;

namespace testCaseExample
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CalculateDiscount_ValidDiscount_ReturnsCorrectPrice()
        {
            // Arrange
            double price = 100.0;
            int discount = 10;

            // Act
            double result = CalculateDiscount.Calculate(price, discount);

            // Assert
            Assert.AreEqual(90.0, result);
        }

        [Test]
        public void CalculateDiscount_Discount100_ReturnsZero()
        {
            // Arrange
            double price = 50.0;
            int discount = 100;

            // Act
            double result = CalculateDiscount.Calculate(price, discount);

            // Assert
            Assert.AreEqual(0.0, result);
        }

        [Test]
        public void CalculateDiscount_Discount1_ReturnsPriceMinusOnePercent()
        {
            // Arrange
            double price = 200.0;
            int discount = 1;

            // Act
            double result = CalculateDiscount.Calculate(price, discount);

            // Assert
            Assert.AreEqual(198.0, result);
        }

        [Test]
        public void CalculateDiscount_InvalidDiscount_ThrowsException()
        {
            // Arrange
            double price = 100.0;
            int discount = 0;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculateDiscount.Calculate(price, discount));
        }

        [Test]
        public void CalculateDiscount_InvalidDiscountOver100_ThrowsException()
        {
            // Arrange
            double price = 100.0;
            int discount = 101;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => CalculateDiscount.Calculate(price, discount));
        }
    }
}