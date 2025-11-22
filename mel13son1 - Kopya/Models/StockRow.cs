using mel13.Models;

public class StockRow
{
    public int StocksRowId { get; set; }
    public int ProductId { get; set; }
    public float StockIn { get; set; }
    public float StockOut { get; set; }
    public DateTime ProcessDate { get; set; }
    public string ProcessType { get; set; }
    public string Note { get; set; }
    public string CreatedBy { get; set; }

    public Product Product { get; set; } // navigation
}


