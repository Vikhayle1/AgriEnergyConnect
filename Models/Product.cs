using System;
using System.Collections.Generic;

namespace AgriEnergyConnect.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public double Price { get; set; }

    public string Plant { get; set; } = null!;

    public string TypeOfproduct { get; set; } = null!;

    public int AvailableQuantity { get; set; }

    public string? ImageUrl { get; set; }

    public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();
}
