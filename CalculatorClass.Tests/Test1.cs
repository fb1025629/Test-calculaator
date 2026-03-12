namespace CalculatorClass.Tests
{
    [TestClass]
    public class CalculatorTests
    {
        [TestMethod]
        public void Add_ShouldReturnSum_WhenGivenTwoPositiveNumbers()
        {
            // Act
            string result = Calculator.addition(1, 2);

            // Assert
            Assert.AreEqual("1 + 2 = 3", result);
        }
        [TestMethod]
        public void Add_ShouldReturnSum_WhenGivenNegativeAndPositiveNumber()
        {
            // Act
            var result = Calculator.addition(-3, 7);

            // Assert 
            Assert.AreEqual("-3 + 7 = 4", result);
        }
        [TestMethod]
        public void sub_ShouldReturnDiffrence_WhenGivenTwoPositiveNumbers()
        {
            // Act
            string result = Calculator.subtraction(10, 5);

            // Assert
            Assert.AreEqual("10 - 5 = 5", result);
        }
        [TestMethod]
        public void sub_ShouldReturnDiffrence_WhenGivenNegativeAndPositiveNumbers()
        {
            // Act
            string result = Calculator.subtraction(-10, 5);

            // Assert
            Assert.AreEqual("-10 - 5 = -15", result);
        }

        [TestMethod]
        public void mult_ShouldReturnProduct_WhenGivenTwoPositiveNumbers()
        {
            // Act
            string result = Calculator.multiplication(4,5);

            // Assert
            Assert.AreEqual("4 * 5 = 20", result);
        }
        [TestMethod]
        public void mult_ShouldReturnProduct_WhenGivenNegativeAndPositiveNumbers()
        {
            // Act
            string result = Calculator.multiplication(-4, 5);

            // Assert
            Assert.AreEqual("-4 * 5 = -20", result);
        }
        [TestMethod]
        public void div_ShouldReturnQuotient_WhenGivenTwoPositiveNumbers()
        {
            // Act
            string result = Calculator.division(30, 60);

            // Assert
            Assert.AreEqual("30 / 60 = 0.5", result);
        }
        [TestMethod]
        public void div_ShouldReturnQuotient_WhenGivenNegativeAndPositiveNumbers()
        {
            // Act
            string result = Calculator.division(-30, 60);

            // Assert
            Assert.AreEqual("-30 / 60 = -0.5", result);
        }
        [TestMethod]
        public void div_ShouldentReturnQuotient_WhenGivenZero()
        {
            // Act
            string result = Calculator.division(40, 0);

            // Assert
            Assert.AreEqual("division by zero is not allowed", result);
        }
    }
}
