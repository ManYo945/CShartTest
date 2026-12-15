# InventoryApp 庫存管理系統

同一個儲存庫提供兩種庫存管理練習。用 **InventoryApi** 串接 HTTP 用戶端，或用 **InventoryApp** 在終端機管理商品與 JSON 檔案。兩者各自儲存資料。

[API 規格與範例](docs/API.md) · [下載與啟動發佈包](docs/DEPLOYMENT.md) · [CI 工作流程](.github/workflows/ci.yml)

## 快速啟動 API

安裝 .NET 10 SDK，在包含 [C_Sharp_FastStart.slnx](C_Sharp_FastStart.slnx) 的目錄開啟 PowerShell。

```powershell
dotnet run --project ./InventoryApi/InventoryApi.csproj --no-launch-profile -- --urls http://127.0.0.1:8095
```

保持服務執行，另開 PowerShell 查詢庫存少於 5 的商品。

```powershell
$base = 'http://127.0.0.1:8095'
Invoke-RestMethod "$base/health/live"
(Invoke-RestMethod "$base/api/products?stockBelow=5").items
```

新啟動的服務應回傳 `Healthy`，並列出電鑽（P002，庫存 3）。商品清單預設只列上架商品。若要包含停賣商品，使用 `GET /api/products?includeInactive=true`。查詢開放匿名存取，寫入需要具備對應角色的 JWT。

> API 使用記憶體儲存。重啟後會恢復 P001 至 P003 三筆範例商品，所有執行期間的修改都會消失。

## 執行 Console 版

```powershell
dotnet run --project ./C_Sharp_FastStart/InventoryApp.csproj
```

可新增、移除商品，依編號或名稱查詢，檢視低庫存、平均價格、庫存總值與分類統計。檔案儲存與載入使用啟動時工作目錄下的 `Data/products.json`。從不同目錄啟動時，請先確認資料檔位置。

## 建置與測試

在儲存庫根目錄依序執行與 CI 相同的檢查。

```powershell
dotnet restore C_Sharp_FastStart.slnx
dotnet build C_Sharp_FastStart.slnx -c Release --no-restore
dotnet test C_Sharp_FastStart.slnx -c Release --no-build
```

GitHub Actions 在 push 與 pull request 時執行上述流程。測試通過後，工作流程發佈 API 並上傳名為 `inventory-api` 的成品，供手動下載。

## 從哪裡讀程式碼

| 想了解的功能 | 入口 |
|---|---|
| API 啟動、JWT 政策、請求記錄與健康檢查 | [Program.cs](InventoryApi/Program.cs) |
| 商品路由、驗證與 HTTP 回應 | [ProductEndpoints.cs](InventoryApi/ProductEndpoints.cs) |
| 搜尋、排序、分頁 | [ProductQueryService.cs](InventoryApi/ProductQueryService.cs) |
| 範例商品與記憶體讀寫 | [MemoryProductRepository.cs](InventoryApi/MemoryProductRepository.cs) |
| Console 選單與檔案儲存 | [主控台專案](C_Sharp_FastStart/) |
| Console 版庫存規則 | [InventoryApp.Core](InventoryApp.Core/) |
| 自動化測試 | [API 測試](InventoryApi.Tests/) · [核心測試](InventoryApp.Core.Tests/) |
| HTTP 用戶端練習 | [HttpPractice](HttpPractice/) |
