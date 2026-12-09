using Microsoft.EntityFrameworkCore;

namespace NewStock.Models;

/// <summary>
/// dbo.[Strategy隔日沖V2] 之 keyless 結果列。
/// </summary>
[Keyless]
public sealed class StrategyDayTradeV2Row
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

    public double? VolumeMA5 { get; set; }

    public double? VolumeToMA5Ratio { get; set; }

    public double? PrevHigh10 { get; set; }

    public double? PrevHigh20 { get; set; }

    public double? ClosePosition { get; set; }

    public double? IntradayHighGain { get; set; }

    public double? BollingerStd20 { get; set; }

    public double? BollingerUpper20 { get; set; }

    public double? BollingerUpperToMA20Ratio { get; set; }

    public double? BollingerBandwidthRatio { get; set; }
}