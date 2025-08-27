using System;
using System.Collections.Generic;

namespace Dal_Repository.Models;

public partial class ShoppingDetail
{
    public int ShoppingDetailsId { get; set; }

    public int ShoppingId { get; set; }

    public int ProdId { get; set; }

    public int Qty { get; set; }

    public virtual Product Prod { get; set; } = null!;

    public virtual Shopping Shopping { get; set; } = null!;
}
