//使用 JSON 檔案保存商品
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

    public bool TrySave(
    IEnumerable<Product> products,
    out string message)
    {
        try
        {
            List<Product> productList = [.. products];

            string json = JsonSerializer.Serialize(
                productList,
                _options
            );

            File.WriteAllText(_filePath, json);

            message =
                $"已儲存 {productList.Count} 種商品至 {_filePath}";

            return true;
        }
        catch (IOException exception)
        {
            message = $"儲存檔案失敗：{exception.Message}";
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            message = "沒有寫入商品檔案的權限";
            return false;
        }
    }

    public bool TryLoad(
    out List<Product> products,
    out string message)
    {
        products = [];

        if (!File.Exists(_filePath))
        {
            message = "尚未建立商品資料檔";
            return false;
        }

        try
        {
            string json = File.ReadAllText(_filePath);

            List<Product>? loadedProducts =
                JsonSerializer.Deserialize<List<Product>>(json);

            if (loadedProducts == null)
            {
                message = "商品檔案中沒有有效資料";
                return false;
            }

            products = loadedProducts;
            message = $"已載入 {products.Count} 種商品";

            return true;
        }
        catch (JsonException)
        {
            message = "商品檔案的 JSON 格式錯誤";
            return false;
        }
        catch (IOException exception)
        {
            message = $"讀取檔案失敗：{exception.Message}";
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            message = "沒有讀取商品檔案的權限";
            return false;
        }
    }
}