using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using mel13.Models;

namespace mel13.Models
{
    public class Department
    {
        
        public int DepartmentId { get; set; }
        public string? Name { get; set; }
        public List<Product>? Products { get; set; }
        public ICollection<ProductDepartment>? ProductDepartments { get; set; }

    }
}
