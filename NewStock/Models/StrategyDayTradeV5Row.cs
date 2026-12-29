namespace NewStock.Models;

public sealed class StrategyDayTradeV5Row
{
    public short StockId { get; set; }
    public DateOnly Date { get; set; }
    public double 收盤價 { get; set; }
}
