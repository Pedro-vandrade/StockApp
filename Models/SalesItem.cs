namespace StockApp.Models
{
    public class SalesItem
    {
        public int Id { get; set; }

        public int Quantity { get; set; }


        // sales price registra o preço no momento da venda
        public decimal SalesPrice { get; set; }

        public int SalesId { get; set; }

        public int ProductId { get; set; }


    }
}
