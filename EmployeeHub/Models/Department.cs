using System.ComponentModel.DataAnnotations;

namespace EmployeeHub.Web.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public ICollection<Employee> Employees { get; set; }
    = new List<Employee>();
    }
}