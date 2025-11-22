using mel13.Models;
using System.ComponentModel.DataAnnotations;

public class ProductCat
{
    public int ProductCatId { get; set; }

    [Required]
    public string CategoryName { get; set; }

    // Navigasyon
    public ICollection<Product> Products { get; set; } = new List<Product>();
   
}
