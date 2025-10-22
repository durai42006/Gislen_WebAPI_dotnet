using System;
using System.Collections.Generic;

namespace ShopSphere.DataAccess.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? Description { get; set; }

    public decimal? ProductPrice { get; set; }

    public int? Stock { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
}
