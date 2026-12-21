using EmployeeManagerApp.Models;
using NUnit.Framework;

namespace EmployeeManagerApp.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ShouldReturn10PercentOfSalary()
        {
            // Arrange
            Employee employee = new Employee
            {
                Salary = 50000m
            };

            // Act
            decimal bonus = employee.CalculateAnnualBonus();

            // Assert
            Assert.AreEqual(5000m, bonus);
        }

        [Test]
        public void CalculateAnnualBonus_WithZeroSalary_ShouldReturnZero()
        {
            // Arrange
            Employee employee = new Employee
            {
                Salary = 0m
            };

            // Act
            decimal bonus = employee.CalculateAnnualBonus();

            // Assert
            Assert.AreEqual(0m, bonus);
        }
    }
}