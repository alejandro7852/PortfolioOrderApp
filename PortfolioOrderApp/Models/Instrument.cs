namespace PortfolioOrderApp.Models
{
    public class Instrument
    {
        public int Id { get; set; }
        public required string Ticker { get; set; }
        public required string Name { get; set; }
        public required string AssetType { get; set; } // "Accion", "Bono", "ETF"
        public decimal Price { get; set; }
    }
}
