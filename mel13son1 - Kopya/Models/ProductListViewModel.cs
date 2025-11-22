namespace mel13.Models
{
    public class ProductListViewModel
    {
        public List<Product> Products { get; set; }
        public List<Department> Departments { get; set; }
        public string CategoryName { get; set; } // Yeni Ekle
    }
}
