using System.ComponentModel.DataAnnotations;

namespace InventoryApi;

public sealed class UpdateProductStatusRequest
{
    [Required(ErrorMessage = "商品上下架狀態為必填")]
    public bool? IsActive { get; set; }
}
