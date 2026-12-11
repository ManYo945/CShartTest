//接收輸入、顯示結果及組裝物件
using InventoryApp;

Console.WriteLine("\n=== 庫存管理系統 ===");

string dataDirectory = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Data"
);

Directory.CreateDirectory(dataDirectory);

string productFilePath = Path.Combine(
    dataDirectory,
    "products.json"
);

Console.WriteLine(
    $"工作目錄：{Directory.GetCurrentDirectory()}"
);

Console.WriteLine(
    $"程式目錄：{AppContext.BaseDirectory}"
);

Console.WriteLine(
    $"商品資料檔：{productFilePath}"
);

InventoryService inventory = new();

IProductRepository repository =
    new ProductFileRepository(productFilePath);

InventoryStorageService storage =
    new(repository);

while (true)
{
    Console.WriteLine("\n=== 庫存管理系統 ===");
    Console.WriteLine($"目前商品種類：{inventory.Count}");

    Console.WriteLine("1. 新增商品");
    Console.WriteLine("2. 查詢商品");
    Console.WriteLine("3. 顯示全部");
    Console.WriteLine("4. 移除商品");
    Console.WriteLine("5. 顯示低庫存商品");
    Console.WriteLine("6. 搜尋商品名稱");
    Console.WriteLine("7. 顯示統計報表");
    Console.WriteLine("8. 顯示分類報表");
    Console.WriteLine("9. 儲存商品資料");
    Console.WriteLine("10. 載入商品資料");
    Console.WriteLine("0. 離開");

    Console.Write("請選擇：");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddProduct(inventory);
            break;

        case "2":
            FindProduct(inventory);
            break;

        case "3":
            PrintAllProducts(inventory);
            break;

        case "4":
            RemoveProduct(inventory);
            break;

        case "5":
            PrintLowStockProducts(inventory);
            break;

        case "6":
            SearchProductsByName(inventory);
            break;

        case "7":
            PrintStatistics(inventory);
            break;

        case "8":
            PrintCategoryReport(inventory);
            break;

        case "9":
            {
                OperationResult result =
                    await storage.SaveAsync(inventory);

                Console.WriteLine(
                    result.Success
                        ? $"成功：{result.Message}"
                        : $"失敗：{result.Message}"
                );
                break;
            }

        case "10":
            {
                OperationResult result =
                    await storage.LoadAsync(inventory);

                Console.WriteLine(
                    result.Success
                        ? $"成功：{result.Message}"
                        : $"失敗：{result.Message}"
                );
                break;
            }

        case "0":
            Console.WriteLine("程式結束");
            return;

        default:
            Console.WriteLine("無效的選項");
            break;
    }
}

static void AddProduct(InventoryService inventory)
{
    Console.Write("商品編號：");
    string? id = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(id))
    {
        Console.WriteLine("商品編號不可為空");
        return;
    }

    id = id.Trim();

    Console.Write("商品名稱：");
    string? nameInput = Console.ReadLine();

    string name = string.IsNullOrWhiteSpace(nameInput)
        ? "未命名商品"
        : nameInput.Trim();

    Console.Write("商品分類：");
    string? category = Console.ReadLine();

    category = string.IsNullOrWhiteSpace(category)
        ? null
        : category.Trim();

    decimal price = ReadPrice();
    int stock = ReadStock();

    Console.Write("商品描述：");
    string? description = Console.ReadLine();

    description = string.IsNullOrWhiteSpace(description)
        ? null
        : description.Trim();

    Product product = new()
    {
        Id = id,
        Name = name,
        Category = category,
        Price = price,
        Stock = stock,
        Description = description
    };

    if (inventory.Add(product))
    {
        Console.WriteLine("新增成功");
    }
    else
    {
        Console.WriteLine("商品編號已存在");
    }
}

static decimal ReadPrice()
{
    while (true)
    {
        Console.Write("商品價格：");
        string? input = Console.ReadLine();

        if (decimal.TryParse(input, out decimal price) &&
            price >= 0)
        {
            return price;
        }

        Console.WriteLine("價格必須是大於或等於 0 的數字");
    }
}

static int ReadStock()
{
    while (true)
    {
        Console.Write("商品數量：");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int stock) &&
            stock >= 0)
        {
            return stock;
        }

        Console.WriteLine("庫存必須是大於或等於 0 的整數");
    }
}

static void FindProduct(InventoryService inventory)
{
    Console.Write("請輸入商品編號：");
    string? id = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(id))
    {
        Console.WriteLine("商品編號不可為空");
        return;
    }

    if (inventory.TryFind(id.Trim(), out Product? product) &&
         product is not null)
    {
        PrintProduct(product);
    }
    else
    {
        Console.WriteLine($"找不到商品：{id}");
    }
}

static void PrintProduct(Product product)
{
    Console.WriteLine($"編號：{product.Id}");
    Console.WriteLine($"名稱：{product.Name}");
    Console.WriteLine($"分類：{product.Category ?? "無"}");
    Console.WriteLine($"價格：{product.Price}");
    Console.WriteLine($"庫存：{product.Stock}");
    Console.WriteLine($"說明：{product.Description ?? "無"}");

    if (product.Stock < 5)
    {
        Console.WriteLine("警告：庫存不足");
    }
}

static void PrintAllProducts(
    InventoryService inventory)
{
    if (inventory.Count == 0)
    {
        Console.WriteLine("目前沒有商品");
        return;
    }

    foreach (Product product in inventory.GetAll())
    {
        PrintProduct(product);
        Console.WriteLine("----------------");
    }

    Console.WriteLine($"庫存總件數： {inventory.GetTotalStock()}");
    Console.WriteLine($"庫存總價值： {inventory.GetTotalValue()}");

    Console.WriteLine("----------------");
    Console.WriteLine("商品摘要：");

    IEnumerable<string> productSummaries = inventory.GetAll()
        .Select(product => $"{product.Id} | {product.Name} | {product.Price} 元");

    foreach (string summary in productSummaries)
    {
        Console.WriteLine(summary);
    }
}

static void RemoveProduct(InventoryService inventory)
{
    Console.Write("輸入移除ID : ");
    string? id = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(id))
    {
        Console.WriteLine("無效ID，移除失敗");
        return;
    }
    id = id.Trim();
    if (inventory.Remove(id))
    {
        Console.WriteLine($"已移除商品：{id}");
    }
    else
    {
        Console.WriteLine($"找不到商品：{id}");
    }
}

static void PrintLowStockProducts(
    InventoryService inventory)
{
    List<Product> lowStockProducts = inventory.GetLowStockProducts(5);

    if (lowStockProducts.Count == 0)
    {
        Console.WriteLine("目前沒有低庫存商品");
        return;
    }

    foreach (Product product in lowStockProducts)
    {
        PrintProduct(product);
        Console.WriteLine("----------------");
    }
}

static void SearchProductsByName(
    InventoryService inventory)
{
    Console.Write("請輸入商品名稱關鍵字：");
    string? keyword = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(keyword))
    {
        Console.WriteLine("搜尋文字不可為空");
        return;
    }

    List<Product> results = inventory.SearchByName(keyword.Trim());

    if (results.Count == 0)
    {
        Console.WriteLine($"找不到包含「{keyword}」的商品");
        return;
    }

    foreach (Product product in results)
    {
        PrintProduct(product);
        Console.WriteLine("----------------");
    }

    Console.WriteLine($"共找到 {results.Count} 筆商品");
}

static void PrintStatistics(
    InventoryService inventory)
{
    if (inventory.Count == 0)
    {
        Console.WriteLine("目前沒有商品可供統計");
        return;
    }

    int lowStockCount = inventory.GetLowStockProducts(5).Count;

    decimal averagePrice = inventory.GetAveragePrice();

    Product? cheapestProduct = inventory.GetAll()
        .MinBy(product => product.Price);

    Product? mostStockedProduct = inventory.GetAll()
        .MaxBy(product => product.Stock);

    Console.WriteLine($"商品種類：{inventory.Count}");
    Console.WriteLine($"低庫存商品：{lowStockCount}");
    Console.WriteLine($"平均價格：{averagePrice:F2}");
    Console.WriteLine(
        $"最便宜商品：{cheapestProduct?.Name ?? "無"}"
    );
    Console.WriteLine(
        $"庫存最多商品：{mostStockedProduct?.Name ?? "無"}"
    );
}

static void PrintCategoryReport(
    InventoryService inventory)
{
    if (inventory.Count == 0)
    {
        Console.WriteLine("目前沒有商品可供分類");
        return;
    }

    var categoryGroups = inventory.GetAll()
        .GroupBy(product => product.Category ?? "未分類",
        StringComparer.OrdinalIgnoreCase)
        .OrderBy(group => group.Key);

    foreach (var group in categoryGroups)
    {
        int productCount = group.Count();

        int totalStock = group.Sum(
            product => product.Stock
        );

        decimal totalValue = group.Sum(
            product => product.Price * product.Stock
        );

        Console.WriteLine($"分類：{group.Key}");
        Console.WriteLine($"商品種類：{productCount}");
        Console.WriteLine($"庫存件數：{totalStock}");
        Console.WriteLine($"庫存價值：{totalValue}");
        Console.WriteLine("----------------");
    }
}
