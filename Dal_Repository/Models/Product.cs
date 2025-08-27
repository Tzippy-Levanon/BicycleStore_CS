using System;
using System.Collections.Generic;

namespace Dal_Repository.Models;

public partial class Product
{
    public int ProdId { get; set; }

    public string ProdName { get; set; } = null!;

    public int CategoryId { get; set; }

    public int CompanyId { get; set; }

    public string ProdDesc { get; set; } = null!;

    public double Price { get; set; }

    public int QtyInInventory { get; set; }

    public DateTime LastDateUpdate { get; set; }

    public string? Image { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<ShoppingDetail> ShoppingDetails { get; set; } = new List<ShoppingDetail>();
}
