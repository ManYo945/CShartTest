# InventoryApi 發佈與啟動

[回首頁](../README.md) · [API 規格](API.md)

本流程在本機啟動 Production 模式的 API，僅監聽回送位址。GitHub Actions 負責產出發佈包，服務由操作者啟動。

## 取得發佈包

**從 GitHub 下載**　在 Actions → .NET CI 選擇成功的執行紀錄，核對分支與 commit，從 Artifacts 下載 `inventory-api`。解壓縮到新的空目錄，保留所有相依檔案。開啟 PowerShell，進入含有 InventoryApi.dll 的目錄。

**從原始碼發佈**　如已安裝 .NET 10 SDK，也可在儲存庫根目錄執行下列指令。

```powershell
dotnet publish ./InventoryApi/InventoryApi.csproj -c Release -o ./artifacts/inventory-api
Set-Location ./artifacts/inventory-api
```

## 啟動

執行發佈包的主機需安裝 ASP.NET Core Runtime 10。用 `dotnet --list-runtimes` 確認清單有 `Microsoft.AspNetCore.App 10.0.x`。

```powershell
$env:DOTNET_ENVIRONMENT = 'Production'
$env:ASPNETCORE_URLS = 'http://127.0.0.1:8095'
$env:Pagination__DefaultPageSize = '2'
dotnet ./InventoryApi.dll
```

| 環境變數 | 效果 |
|---|---|
| DOTNET_ENVIRONMENT | 選擇執行環境。只有 Development 會註冊 /api/debug/error |
| ASPNETCORE_URLS | 設定監聽位址與連接埠。若 8095 已被占用，請一併修改下方驗證網址 |
| Pagination__DefaultPageSize | 覆寫 Pagination:DefaultPageSize。預設 10，允許 1 至 100，超出範圍會導致啟動失敗 |

這些設定適用於目前 PowerShell 工作階段與從中啟動的程序。調整後須重新啟動 API。Release 決定建置方式，Production 決定執行環境。

## 驗證發佈包

另開 PowerShell，依序執行。

```powershell
$base = 'http://127.0.0.1:8095'
Invoke-RestMethod "$base/health/live"
Invoke-RestMethod "$base/api/products" | Select-Object page, pageSize, totalCount
curl.exe -i "$base/api/debug/error"
```

| 檢查 | 全新啟動的預期結果 |
|---|---|
| 健康檢查 | 200 Healthy，表示服務可回應。此檢查沒有測試資料庫或 JWT |
| 商品清單 | page = 1、pageSize = 2、totalCount = 3 |
| 測試例外路由 | Production 回傳 404。Development 中此端點會刻意觸發 500 |

## 寫入權限與記錄

公開查詢可直接驗證。若要測試寫入，需另行提供 Bearer 驗證設定，包括信任的簽發者、受眾與簽章驗證資訊，並使用具備[所需角色](API.md)的有效 Token。發佈包不包含開發機的 User Secrets。請勿將金鑰或有效 Token 提交至儲存庫。

請求記錄輸出到服務的主控台。從 HTTP 回應標頭取得 `X-Request-Id`，在 `InventoryApi.Requests` 的 JSON 記錄中搜尋同值的 `RequestId`，即可比對路徑、狀態碼與耗時。需要長期保留時，請由執行環境收集主控台輸出。

## 停止與回復

在服務視窗按 Ctrl+C 停止。若新版驗證失敗，保留失敗版本的記錄，切換到上一份已驗證的發佈目錄，以相容設定重新啟動並重跑上述檢查。每次重啟都會重設記憶體中的商品，切換版本也無法復原異動。
