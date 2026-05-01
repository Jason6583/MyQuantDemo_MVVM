namespace MyQuantDemo.Models
{
    public class MainContractInfo
    {
        public string ProductId { get; set; }      // 产品代码，如 SHFE.rb
        public string ProductName { get; set; }    // 产品名称
        public string MainSymbol { get; set; }     // 主力合约代码
        public string Exchange { get; set; }       // 交易所
        public string ContractMonth { get; set; }  // 合约月份
        public string ContinuousType { get; set; }  // 连续合约类型: Main, SubMain, Month00, Month01等
        public override string ToString()
        {
            return $"{ProductName}({ProductId}) -> 主力: {MainSymbol}";
        }
    }
}