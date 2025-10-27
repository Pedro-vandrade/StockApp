namespace StockApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public int QuantityStock { get; set; }

        public double Price { get; set; }

        public int CatedoryID { get; set; }
    }
}
