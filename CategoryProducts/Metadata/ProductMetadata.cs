using System.ComponentModel.DataAnnotations;

namespace CategoryProducts.Metadata
{
  internal class ProductMetadata
  {
    [Required(ErrorMessage = "商品名稱未填寫")]
    [Display(Name = "商品名稱")]
    [StringLength(maximumLength: 50, MinimumLength = 2, ErrorMessage = "商品名稱最少2個字")]

    public string ProductName { get; set; }

    [DisplayFormat(DataFormatString = "{0:C}")]
    public decimal? UnitPrice { get; set; }


    [Display(Name = "訂購單位")]
    [Range(1,2,ErrorMessage ="訂購單位必須介於1-10之間")]
    public short? UnitsOnOrder { get; set; }

  }
}