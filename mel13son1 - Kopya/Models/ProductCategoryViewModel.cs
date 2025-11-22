using mel13.Models;

public class ProductCategoryViewModel
{
    public List<ProductCat> Categories { get; set; }
    public List<Product> Products { get; set; }
    public int? SelectedCategoryId { get; set; }

    // Yeni alanlar
    public double? CountedQuantity { get; set; } // Son sayım değeri
    public double? Difference { get; set; } // Fark
}
