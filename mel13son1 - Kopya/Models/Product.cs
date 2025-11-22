using mel13.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mel13.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        // Navigasyon property - opsiyonel
        public ICollection<ProductDepartment>? ProductDepartments { get; set; } = new List<ProductDepartment>();

        public int? ProductCatId { get; set; } // FK
        public ProductCat? ProductCat { get; set; }

        public ICollection<ProductProductCat>? ProductProductCats { get; set; } = new List<ProductProductCat>();
        public string? ExtraValue { get; set; }
        public ICollection<StockRow> StockRows { get; set; }

        [NotMapped] // Bu alan veritabanına eklenmez
        public float CurrentStock { get; set; }

    }
}
