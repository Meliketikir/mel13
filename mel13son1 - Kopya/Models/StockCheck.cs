using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mel13.Models
{
    [Table("StockChecks")]
    public class StockCheck
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Required]
        public double CountedQuantity { get; set; }

        [Required]
        public DateTime CountDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string CreatedBy { get; set; }
    }
}
