using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mel13.Models
{
    public class ProductStatus
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public string? Sube { get; set; }
        public int Sutun { get; set; }
        public bool Durum { get; set; }

        public Product? Product { get; set; }
    }
}
