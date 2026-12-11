using System.Text.Json;

namespace InventoryApp;

public class ProductFileRepository(string filePath)
    : IProductRepository
{
    private readonly string _filePath = filePath;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public async Task<OperationResult> SaveAsync(
        IEnumerable<Product> products)
    {
        try
        {
            List<Product> productList = [.. products];

            string json = JsonSerializer.Serialize(
                productList,
                _options
            );

            await File.WriteAllTextAsync(
                _filePath,
                json
            );

            return new OperationResult(
                true,
                $"已儲存 {productList.Count} 種商品至 {_filePath}"
            );
        }
        catch (IOException exception)
        {
            return new OperationResult(
                false,
                $"儲存檔案失敗：{exception.Message}"
            );
        }
        catch (UnauthorizedAccessException)
        {
            return new OperationResult(
                false,
                "沒有寫入商品檔案的權限"
            );
        }
    }

    public async Task<LoadProductsResult> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new LoadProductsResult(
                false,
                [],
                "尚未建立商品資料檔"
            );
        }

        try
        {
            string json =
                await File.ReadAllTextAsync(_filePath);

            List<Product>? products =
                JsonSerializer.Deserialize<List<Product>>(
                    json
                );

            if (products == null)
            {
                return new LoadProductsResult(
                    false,
                    [],
                    "商品檔案中沒有有效資料"
                );
            }

            return new LoadProductsResult(
                true,
                products,
                $"已載入 {products.Count} 種商品"
            );
        }
        catch (JsonException)
        {
            return new LoadProductsResult(
                false,
                [],
                "商品檔案的 JSON 格式錯誤"
            );
        }
        catch (IOException exception)
        {
            return new LoadProductsResult(
                false,
                [],
                $"讀取檔案失敗：{exception.Message}"
            );
        }
        catch (UnauthorizedAccessException)
        {
            return new LoadProductsResult(
                false,
                [],
                "沒有讀取商品檔案的權限"
            );
        }
    }
}