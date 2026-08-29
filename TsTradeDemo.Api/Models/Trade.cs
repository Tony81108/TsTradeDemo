namespace TsTradeDemo.Api.Models
{
    public class Trade
    {
        public int Id { get; set; }

        public string StockCode { get; set; }

        public string StockName { get; set; }

        public string TradeType { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public DateTime TradeDate { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
