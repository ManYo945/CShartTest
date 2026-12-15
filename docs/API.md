# Inventory API 使用指南

[回首頁](../README.md) · [部署與診斷](DEPLOYMENT.md)

以下範例使用本機位址 `http://127.0.0.1:8095`。商品 ID 比對忽略大小寫。

| 方法與路徑 | 權限 | 成功回應 |
|---|---|---|
| GET / | 公開 | 200 服務訊息 |
| GET /health/live | 公開 | 200 Healthy |
| GET /api/products | 公開 | 200 分頁結果 |
| GET /api/products/{id} | 公開 | 200 商品 |
| POST /api/products | InventoryStaff 或 Admin | 201 商品及 Location 標頭 |
| PUT /api/products/{id} | InventoryStaff 或 Admin | 200 更新後的商品 |
| PATCH /api/products/{id}/status | InventoryStaff 或 Admin | 200 更新後的商品 |
| DELETE /api/products/{id} | Admin | 204 空回應 |

## 查詢與分頁

```http
GET /api/products?sort=price_asc&page=2&pageSize=2 HTTP/1.1
Host: 127.0.0.1:8095
```

以初始資料查詢，第二頁只有一筆，`totalCount` 仍是分頁前符合條件的三筆。

```json
{
  "items": [
    { "id": "P002", "name": "電鑽", "price": 2500, "stock": 3, "description": "充電式電鑽", "isActive": true }
  ],
  "page": 2,
  "pageSize": 2,
  "totalCount": 3
}
```

| 參數 | 規則 |
|---|---|
| includeInactive | 預設 false，只列上架商品。傳 true 同時列出上架與停賣商品。狀態篩選在計算 totalCount 和分頁前完成 |
| q | 只搜尋名稱，去除關鍵字首尾空白後做子字串比對，忽略大小寫。空白不篩選 |
| stockBelow | 非負整數，僅保留庫存嚴格小於門檻的商品 |
| sort | 預設為 id，另支援 price_asc、price_desc。同價時依 ID 升冪 |
| page | 從 1 開始，超過最後一頁時 items 為空陣列 |
| pageSize | 1 至 100，預設 10，可由部署設定覆寫 |

同時指定 q 與 stockBelow 時，商品須符合兩項條件。若只要單筆商品，可直接呼叫 `GET /api/products/P002`，回應為商品物件。

## 寫入商品

將下列 `<token>` 替換成 API 信任且具有對應角色的 JWT。POST 與 PUT 均接受 JSON。

| 欄位 | 規則 |
|---|---|
| name | 必填，不能全為空白，最多 100 個字元 |
| price | 必填，十進位數值，0 至 999999999 |
| stock | 必填，整數，0 至 2147483647 |
| description | 選填，最多 500 個字元。省略、null 或全空白都存為 null |

### 1. 新增

```http
POST /api/products HTTP/1.1
Host: 127.0.0.1:8095
Authorization: Bearer <token>
Content-Type: application/json

{"name":"活動扳手","price":320,"stock":5,"description":"八吋"}
```

伺服器產生 ID。全新啟動後首次成功新增會得到 `201 Created` 和 `Location: /api/products/P004`。後續請使用實際回傳的 Location 查詢。重送同名商品會得到 409，名稱比對忽略大小寫及首尾空白。

### 2. 完整取代

```http
PUT /api/products/P004 HTTP/1.1
Host: 127.0.0.1:8095
Authorization: Bearer <token>
Content-Type: application/json

{"name":"活動扳手","price":300,"stock":4}
```

ID 維持 P004。這次省略了 description，原本的「八吋」會被清為 null。現行 PUT 允許改成其他商品的名稱，只有 POST 會檢查重名。

### 3. 停賣與重新上架

新商品預設上架。一般 PUT 保留目前的上下架狀態。需要停賣時，對指定商品發送以下請求。

```http
PATCH /api/products/P004/status HTTP/1.1
Host: 127.0.0.1:8095
Authorization: Bearer <token>
Content-Type: application/json

{"isActive":false}
```

沿用上一步的商品，回應為 HTTP 200。

```json
{"id":"P004","name":"活動扳手","price":300,"stock":4,"description":null,"isActive":false}
```

- 重複停賣仍回傳 200。重新上架時將請求內容改為 `{"isActive":true}`。
- 缺少 isActive 或傳入 null 會回傳 400。商品不存在時回傳 404。
- 停賣後，`GET /api/products` 隱藏該商品，`GET /api/products?includeInactive=true` 和 `GET /api/products/P004` 仍可公開查詢。停賣商品仍占用原名稱。

### 4. 刪除

```http
DELETE /api/products/P004 HTTP/1.1
Host: 127.0.0.1:8095
Authorization: Bearer <token>
```

使用 Admin 身分第一次刪除得到 204，再次刪除同一 ID 得到 404。

## 錯誤處理

具有寫入權限時，對 P001 發送 PUT 且只提供 `{"name":"資料不完整"}`，會收到 HTTP 400。下方省略每次請求都會變動的追蹤欄位。

```json
{
  "type": "urn:inventory-api:problem:validation-failed",
  "title": "Request 驗證失敗",
  "status": 400,
  "detail": "一個或多個欄位不符合規則",
  "instance": "/api/products/P001",
  "code": "validation_failed",
  "errors": {
    "Price": ["商品價格為必填"],
    "Stock": ["商品庫存為必填"]
  }
}
```

| 狀態 | 用戶端處理方式 |
|---|---|
| 400 | 檢查 JSON、型別與欄位。格式錯誤或查詢參數錯誤時，未必有相同的 code 或 errors |
| 401 | 確認是否提供有效的 Bearer Token |
| 403 | 確認使用者角色是否符合端點權限 |
| 404 | 商品不存在時 code 為 product_not_found。路由不存在也可能回傳 404 |
| 409 | POST 名稱重複，code 為 duplicate_product_name |
| 500 | 記下時間、路徑與回應標頭 X-Request-Id，交由維運人員查詢記錄 |
