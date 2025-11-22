using mel13.Models;

namespace mel13.Models
{
    public class ProductProductCat
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int ProductCatId { get; set; }
        public ProductCat ProductCat { get; set; }
    }
}
