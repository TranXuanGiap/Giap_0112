using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Giap_0112.Models;

public partial class Product
{
    public string? ProductId { get; set; }

    public string? ProductName { get; set; } 

    public string? CategoryId { get; set; } 
    [Range(1,40, ErrorMessage ="Tien phai trong khoang do")]
    public decimal ProductPrice { get; set; }
    [RegularExpression(@".*\.(jpg|png|pdf)$", ErrorMessage = "Mo ta chi chua cac ky tu chu, so va dau cau")]
    public string? ProductImage { get; set; }

    public int ProductPublication { get; set; }

    public virtual Category? Category { get; set; } 
}
