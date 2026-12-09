using Microsoft.EntityFrameworkCore;

namespace NewStock.Models;

/// <summary>
/// dbo.[Strategy隔日沖V3昨日漲停] 之 keyless 結果列。
/// </summary>
[Keyless]
public sealed class StrategyDayTradeV3PreviousLimitUpRow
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

    public long? Volume2DaysAgo { get; set; }

    public double? Close2DaysAgo { get; set; }

    public double? Change2DaysAgo { get; set; }

    public double? VolumeTo2DaysAgoRatio { get; set; }

    public double? TurnoverValue { get; set; }
}
