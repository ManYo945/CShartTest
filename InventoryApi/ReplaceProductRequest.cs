using System.ComponentModel.DataAnnotations;

namespace InventoryApi;

public class ReplaceProductRequest
{
    [Required(ErrorMessage = "商品名稱為必填")]
    [MaxLength(
        100,
        ErrorMessage = "商品名稱不可超過 100 個字元"
    )]
    public string? Name { get; set; }

    [Required(ErrorMessage = "商品價格為必填")]
    [Range(
        typeof(decimal),
        "0",
        "999999999",
        ErrorMessage = "商品價格必須介於 0 到 999999999"
    )]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "商品庫存為必填")]
    [Range(
        0,
        int.MaxValue,
        ErrorMessage = "商品庫存不可小於 0"
    )]
    public int? Stock { get; set; }

    [MaxLength(
        500,
        ErrorMessage = "商品說明不可超過 500 個字元"
    )]
    public string? Description { get; set; }
}