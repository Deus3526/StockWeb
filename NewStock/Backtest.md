# 選股後表現 API

在 `NewStock` 資料庫執行[回測 SQL](../CursorData/NewStock/dbo.BacktestStockSignals.StoredProcedure.sql)。可直接用檔頭的 `EXEC` 範例看結果，也可部署 `NewStock` Web API 呼叫。預存程序不需新增資料表；`OPENJSON` 需要資料庫相容性層級 130 以上。

選股 API 跑完後，用 `POST /api/Backtest/Run` 傳入 `{ "stockId": 2330, "date": "2026-05-15" }` 的 JSON 陣列。若選股結果的簡表只有 `stockId`，就用呼叫選股 API 時的交易日作為 `date`；也可直接取 `detailResult` 中的 `stockId` 與 `date`。請求範例在 `NewStock.http`。單批最多 10,000 筆，保留原順序與重複訊號；沒有選股時可送 `[]`。

例如串接現有的「10 日線放量上漲」策略：

```powershell
$base = 'http://localhost:5247'
$date = '2026-05-15'
$selected = Invoke-RestMethod "$base/api/Strategy/TenDayLineVolumeRise?date=$date"
$signals = @($selected.result | ForEach-Object { @{ stockId = $_.stockId; date = $date } })
Invoke-RestMethod "$base/api/Backtest/Run" -Method Post -ContentType 'application/json' `
    -Body (ConvertTo-Json -InputObject $signals -Compress)
```

### 調整觀察期間
目前一次看一個期間，預設 T+1。要看 T+5，只需把 SQL 開頭的 `@TradingDays` 改成 `5` 再部署 SQL。`LEAD()` 按個股及日期找第 N 筆後續的有效盤後行情；只計入有成交、收盤價大於 0 的列。因此這裡的 T+N 是個股的第 N 個有效成交日，不是市場交易日曆的第 N 天。

`ForwardPrices` 用 `LEAD()` 取出 T+N 當天的日期、最高價、最低價和收盤價，`ForwardReturns` 再用這些價格算報酬。

### 回傳結果
- `count` 是輸入筆數。`result` 每筆包含 `stockId`、買入日（`date`）、買入日原始 `收盤價`、`觀察天數`、`目標日期`、`目標期間內最高價`、`目標期間內最低價`、`目標期間末收盤價`。`觀察天數` 以個股有效成交日計數。
- `目標期間內最高價` 和 `目標期間內最低價` 沿用 T+N 當天的高低價，不是整段期間的最高、最低。三種報酬率都是用 T+N 當天對應價格與買入收盤價比較；SQL 保留小數，API 則回傳百分比字串，例如 `"6%"`、`"-4.25%"`，最多顯示兩位小數。
- 買入日沒有有效盤後行情時，不順延買入；買入後沒有足夠的有效行情，算不出的欄位為 `null`。目標日的高低價直接用原值，不額外檢查與收盤價的關係。

買入價使用盤後未還原收盤價，未計入股息、費用或滑價。若名單在收盤後才產生，同日收盤僅為比較基準；盤中最高報酬也不是可保證成交的報酬。
