namespace StockApp.Models
{
    public class SalesRecord
    {

        public int SalesId { get; set; }

        public DateTime SaleDate { get; set; }

        public double TotalPrice { get; set; }

        public int ClientID { get; set; }

        
    }
    public enum Status
    {
        PENDING = 0,
        BILLED = 1,
        CANCELLED = 2
    }
}
