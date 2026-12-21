using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string Position { get; set; } = "";

        [Range(0, 1000000)]
        public decimal Salary { get; set; }

        public decimal CalculateAnnualBonus()
        {
            return Salary * 0.10m;
        }
    }
}