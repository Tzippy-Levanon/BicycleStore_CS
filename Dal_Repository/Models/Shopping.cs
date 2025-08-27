using System;
using System.Collections.Generic;

namespace Dal_Repository.Models;

public partial class Shopping
{
    public int ShoppingId { get; set; }

    public int CustId { get; set; }

    public DateTime ShoppingDate { get; set; }

    public double SumToPay { get; set; }

    public bool IsPayed { get; set; }

    public string? Note { get; set; }

    public virtual ICollection<ShoppingDetail> ShoppingDetails { get; set; } = new List<ShoppingDetail>();
}
