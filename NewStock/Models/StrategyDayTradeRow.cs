using Microsoft.EntityFrameworkCore;

namespace NewStock.Models;

/// <summary>
/// dbo.[Strategy隔日沖] 之 keyless 結果列。
/// </summary>
[Keyless]
public sealed class StrategyDayTradeRow
{
    public required string StockName { get; set; }

    public short StockId { get; set; }

    public DateOnly Date { get; set; }

    public double 開盤價 { get; set; }

    public double 最高價 { get; set; }

    public double 最低價 { get; set; }

    public double 收盤價 { get; set; }

    public long 成交量 { get; set; }

    public double 漲幅 { get; set; }

    public long? PrevVolume { get; set; }

    public double? PrevClose { get; set; }

    public double? PrevChange { get; set; }

    public double? MA5 { get; set; }

    public double? MA10 { get; set; }

    public double? MA20 { get; set; }

    public double? MA60 { get; set; }

    public double? MA120 { get; set; }

    public double? BollingerStd20 { get; set; }

    public double? BollingerUpper20 { get; set; }

    public double? BollingerUpperToMA20Ratio { get; set; }

    public double? VolumeShrinkRatio { get; set; }

    public double? VolumeShrinkPct { get; set; }

    public DateOnly? WeekDate { get; set; }

    public double? WeekMA10 { get; set; }

    public double? WeekMA20 { get; set; }

    public double? WeekMA60 { get; set; }

    public double? WeekMA120 { get; set; }

    public DateOnly? MonthDate { get; set; }

    public double? MonthMA10 { get; set; }

    public double? MonthMA20 { get; set; }

    public double? MonthMA60 { get; set; }
}