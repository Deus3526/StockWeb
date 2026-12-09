using Microsoft.EntityFrameworkCore;

namespace NewStock.Models;

/// <summary>
/// dbo.[Strategy10日線放量上漲] 之 keyless 結果列。
/// </summary>
[Keyless]
public sealed class StrategyTenDayLineVolumeRiseRow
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

    public double? PrevMA5 { get; set; }

    public double? PrevMA10 { get; set; }

    public double? PrevMA20 { get; set; }

    public double? PrevMA60 { get; set; }

    public double? PrevMA120 { get; set; }

    public double? PrevCloseToMA5DistanceRatio { get; set; }

    public double? PrevCloseToMA10DistanceRatio { get; set; }

    public double? PrevCloseToMA20DistanceRatio { get; set; }

    public double? PrevVolumeMA5 { get; set; }

    public double? VolumeToPrevMA5Ratio { get; set; }

    public double? VolumeToPrevVolumeRatio { get; set; }

    public int? VolumeExpansionScore { get; set; }

    public double? PrevMaxVolume20 { get; set; }

    public double? VolumeToPrevMaxVolume20Ratio { get; set; }

    public double? PrevMaxClose10 { get; set; }

    public double? BreakoutFromPrevMaxClose10Pct { get; set; }

    public double? TurnoverValue { get; set; }
}
