namespace MyQuantDemo.Models
{
    public class BarDisplayModel
    {
        public DateTime TradeDate { get; set; }
        public string Symbol { get; set; }
        public string Frequency { get; set; }
        public double Open { get; set; }
        public double High { get; set; }
        public double Low { get; set; }
        public double Close { get; set; }
        public double Volume { get; set; }
        public double Position { get; set; }
    }
}
