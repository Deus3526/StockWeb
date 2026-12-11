using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using NewStock.Models;
using NewStock.Services;

namespace NewStock.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public sealed class BacktestController(BacktestService backtestService) : ControllerBase
{
    /// <summary>以入選日收盤為基準，計算 SQL 設定的交易日期間表現。</summary>
    [HttpPost]
    [ProducesResponseType(typeof(BacktestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BacktestResponse>> Run(
        [FromBody, MaxLength(10_000)] BacktestSignal?[] signals,
        CancellationToken cancellationToken)
    {
        var nullIndex = Array.IndexOf(signals, null);
        if (nullIndex >= 0)
        {
            ModelState.AddModelError($"[{nullIndex}]", "每筆資料都必須包含 stockId 和 date。");
            return ValidationProblem(ModelState);
        }

        var response = await backtestService.RunAsync(
            Array.ConvertAll(signals, static signal => signal!), cancellationToken);
        return Ok(response);
    }
}
