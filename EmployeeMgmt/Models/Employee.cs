using System.ComponentModel.DataAnnotations;

namespace EmployeeMgmt.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public double Salary { get; set; }
        public string? Address { get; set; }
        public bool Disabled { get; set; }
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }
}
