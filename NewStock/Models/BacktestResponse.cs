using NewStock.Extensions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace NewStock.Models;

public sealed record BacktestSignal
{
    [Range(1, short.MaxValue)]
    public required short StockId { get; init; }

    public required DateOnly Date { get; init; }
}

/// <summary>保留 SQL 回傳的小數報酬率，API 只輸出百分比字串。</summary>
public sealed class BacktestResult
{
    public short StockId { get; set; }
    public DateOnly Date { get; set; }
    [JsonIgnore] public double? 收盤價 { get; set; }
    [JsonIgnore] public int 觀察天數 { get; set; }
    public DateOnly? 目標日期 { get; set; }
    [JsonIgnore] public double? 目標期間內最高價 { get; set; }
    [JsonIgnore] public double? 目標期間末收盤價 { get; set; }
    [JsonIgnore] public double? 目標期間內最低價 { get; set; }

    [JsonIgnore]
    public double? 目標期間內最高報酬率 { get; set; }

    [JsonIgnore]
    public double? 目標期間末收盤報酬率 { get; set; }

    [JsonIgnore]
    public double? 目標期間內最低報酬率 { get; set; }

    [NotMapped, JsonPropertyName(nameof(目標期間內最高報酬率))]
    public string? 目標期間內最高報酬率文字 => 目標期間內最高報酬率.ToPercentageText();

    [NotMapped, JsonPropertyName(nameof(目標期間末收盤報酬率))]
    public string? 目標期間末收盤報酬率文字 => 目標期間末收盤報酬率.ToPercentageText();

    [NotMapped, JsonPropertyName(nameof(目標期間內最低報酬率))]
    public string? 目標期間內最低報酬率文字 => 目標期間內最低報酬率.ToPercentageText();
}

public class BacktestResponse
{
    public BacktestResponse(IReadOnlyList<BacktestResult> Result)
    {
        this.Count = Result.Count;
        this.Result = Result;
        this.隔日沖總和計算 = new 隔日沖總和計算(Result);
    }

    public int Count { get; }
    public IReadOnlyList<BacktestResult> Result { get; }
    public 隔日沖總和計算 隔日沖總和計算 { get; }

}
public class 隔日沖總和計算
{
    public 隔日沖總和計算(IReadOnlyList<BacktestResult> Result)
    {
        this.Result = Result;
    }

    private readonly IReadOnlyList<BacktestResult> Result;
    private double Target = 0.05;
    public string 目標門檻 => Target.ToPercentageText();
    public string 成功比率 => (Result.Where(x => x.目標期間內最高報酬率 >= Target).Count() / (double)Result.Count()).ToPercentageText();
}

