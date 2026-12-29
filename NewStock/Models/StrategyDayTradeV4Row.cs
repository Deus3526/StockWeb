using System.Text.Json.Serialization;

namespace NewStock.Models;

public sealed class StrategyDayTradeV4Row
{
    public short StockId { get; set; }
    public DateOnly Date { get; set; }
    public double 收盤價 { get; set; }

    [JsonPropertyName("ma10")]
    public double MA10 { get; set; }

    [JsonPropertyName("ma20")]
    public double MA20 { get; set; }

    [JsonPropertyName("ma60")]
    public double MA60 { get; set; }

    [JsonPropertyName("ma120")]
    public double MA120 { get; set; }
}
