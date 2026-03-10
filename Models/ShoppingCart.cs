using System;
using System.Collections.Generic;

namespace AgriEnergyConnect.Models;

public partial class ShoppingCart
{
    public int CartItemId { get; set; }

    public string Uuid { get; set; } = null!;

    public int? OrderId { get; set; }

    public int? ProductId { get; set; }

    public int? Quantity { get; set; }

    public bool IsPurchased { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Product? Product { get; set; }

    public virtual User Uu { get; set; } = null!;
}
