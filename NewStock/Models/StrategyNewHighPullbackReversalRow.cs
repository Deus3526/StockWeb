using Microsoft.EntityFrameworkCore;

namespace NewStock.Models;

/// <summary>
/// dbo.[Strategy創高後拉回止跌] 之 keyless 結果列。
/// </summary>
[Keyless]
public sealed class StrategyNewHighPullbackReversalRow
{
    public required string StockName { get; set; }

    public short StockId { get; set; }

    public DateOnly Date { get; set; }

    public required string DataType { get; set; }

    public double 開盤價 { get; set; }

    public double 最高價 { get; set; }

    public double 最低價 { get; set; }

    public double 收盤價 { get; set; }

    public long 成交量 { get; set; }

    public double 漲幅 { get; set; }

    public DateOnly? RecentHighDate { get; set; }

    public double? RecentHighPrice { get; set; }

    public double? PullbackFromHighRatio { get; set; }

    public DateOnly? DownDate { get; set; }

    public double? DownOpen { get; set; }

    public double? DownClose { get; set; }

    public double? DownChange { get; set; }

    public double? DownBodyTop { get; set; }

    public double? BreakBodyTopRatio { get; set; }

    public double? MA10 { get; set; }

    public double? MA20 { get; set; }

    public double? BollingerStd20 { get; set; }

    public double? BollingerUpper20 { get; set; }

    public double? BollingerLower20 { get; set; }

    public double? BollingerBandwidthRatio { get; set; }
}