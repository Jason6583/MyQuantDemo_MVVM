namespace MyQuantDemo.Models
{
    public class MainContractInfo
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string MainSymbol { get; set; }
        public string Exchange { get; set; }
        public string ContractMonth { get; set; }
        public DateTime LastTradeDate { get; set; }
        public string DeliveryMonth { get; set; }
    }
}
