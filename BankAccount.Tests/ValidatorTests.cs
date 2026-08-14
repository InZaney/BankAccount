

namespace BankAccount.Tests
{
    [TestClass()]
    public class ValidatorTests
    {
        [TestMethod()]
        [DataRow(10, 10)]
        [DataRow(5.001, 5.001)]
        [DataRow(1.000005, 1.000005)]
        public void IsWithinRange_MinInclusiveBound_ReturnsTrue(double minBoundary, double valueToCheck)
        {
            //Arrange - arrange all the data we need for the test
            Validator validator = new();
            double maxBoundary = 100;

            //Act - call method we're testing
            bool result = validator.IsWithinRange(valueToCheck, minBoundary, maxBoundary);

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod()]

        public void IsWithinRange_MaxInclusiveBound_ReturnsTrue()
        {
            //Arrange - arrange all the data we need for the test
            Validator validator = new();
            double minBoundary = 1;
            double maxBoundary = 10;
            double valueToCheck = 10;

            //Act - call method we're testing
            bool result = validator.IsWithinRange(valueToCheck, minBoundary, maxBoundary);

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod()]
        [DataRow(50, 1, 100)]
        [DataRow(1.000001, 1, 100)]
        [DataRow(99.999999, 1, 100)]
        [DataRow(-40, -100, 10)]
        public void IsWithinRange_ValueWithinRange_ReturnTrue(double valueToCheck, double minBoundary, double maxBoundary)
        {
            //Arrange
            Validator validator = new();

            //Act
            bool result = validator.IsWithinRange(valueToCheck, minBoundary, maxBoundary);

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod()]
        public void IsWithinRange_ValueLessThanMinBoundary_ReturnFalse()
        {
            //Arrange
            Validator validator = new();
            double valueToCheck = 5;
            double minBoundary = 6;
            double maxBoundary = 100;

            //Act
            bool result = validator.IsWithinRange(valueToCheck, minBoundary, maxBoundary);

            //Assert
            Assert.IsFalse(result);
        }

        [TestMethod()]
        public void IsWithinRange_ValueGreaterThanMaxBoundary_ReturnFalse()
        {
            //Arrange
            Validator validator = new();
            double valueToCheck = 1001;
            double minBoundary = 0;
            double maxBoundary = 1000;

            //Act
            bool result = validator.IsWithinRange(valueToCheck, minBoundary, maxBoundary);

            //Assert
            Assert.IsFalse(result);
        }

        [TestMethod()]
        public void IsWithinRange_MinBoundaryGreaterThanMaxBoundary_ThrowsArgumentException()
        {
            Validator validator = new();
            double valueToCheck = 50;
            double minBoundary = 100;
            double maxBoundary = 0;

            Assert.Throws<ArgumentException>(() => validator.IsWithinRange(valueToCheck, minBoundary, maxBoundary));
        }
    }
}