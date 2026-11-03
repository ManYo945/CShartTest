# InventoryApp

使用 C# 與 .NET 10 建立的主控台庫存管理系統。

此專案用於練習集合、LINQ、JSON 檔案持久化、
物件導向設計、Repository Pattern、依賴注入及 Git 工作流程。

## 功能

- 新增與移除商品
- 使用商品編號查詢
- 使用名稱關鍵字搜尋
- 顯示低庫存商品
- 計算商品數量、平均價格與庫存總價值
- 依商品分類產生統計報表
- 將商品序列化為 JSON
- 從 JSON 載入商品資料
- 驗證商品編號、價格與庫存

## 使用技術

- C#
- .NET 10
- LINQ
- System.Text.Json
- .NET CLI
- Git

## 專案結構

```text
InventoryApp.slnx
├─ InventoryApp.Core
│  ├─ Product.cs
│  └─ InventoryService.cs
│
└─ C_Sharp_FastStart
   ├─ Program.cs
   ├─ IProductRepository.cs
   ├─ ProductFileRepository.cs
   ├─ MemoryProductRepository.cs
   └─ InventoryStorageService.cs
```

### InventoryApp.Core

包含商品模型及庫存商業規則，不依賴主控台或 JSON。

### C_Sharp_FastStart

負責主控台輸入輸出、檔案儲存及程式組裝。

## 系統需求

- .NET 10 SDK
- 支援 .NET 的終端機
- Windows、Linux 或 macOS

## 建置

在 Repository 根目錄執行：

```powershell
dotnet restore
dotnet build .\InventoryApp.slnx
```

## 執行

```powershell
dotnet run --project .\C_Sharp_FastStart\InventoryApp.csproj
```

## 資料儲存

商品資料會以 JSON 格式儲存在程式工作目錄下：

```text
Data/products.json
```
## 架構

專案將不同責任分開：

- `Product`：商品資料模型
- `InventoryService`：商品驗證、正規化、查詢及統計
- `IProductRepository`：定義商品儲存契約
- `ProductFileRepository`：JSON 檔案實作
- `MemoryProductRepository`：記憶體實作
- `InventoryStorageService`：協調庫存服務與 Repository
- `Program`：主控台介面與依賴組裝

## 後續規劃

- 加入自動化測試
- 改用資料庫儲存
- 建立 ASP.NET Core Web API