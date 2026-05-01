namespace MyQuantDemo.Models
{
    // 用于DataGrid绑定的显示模型
    public class BarDisplayModel
    {
        public DateTime TradeDate { get; set; }      // 交易日期
        public string Symbol { get; set; }           // 合约代码
        public double Open { get; set; }             // 开盘价
        public double High { get; set; }             // 最高价
        public double Low { get; set; }              // 最低价
        public double Close { get; set; }            // 收盘价
        public double Volume { get; set; }             // 成交量
        public double Position { get; set; }           // 持仓量
        public double Amount { get; set; }           // 成交额
    }
}
