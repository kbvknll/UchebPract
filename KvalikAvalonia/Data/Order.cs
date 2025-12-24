using System;
using System.Collections.Generic;

namespace KvalikAvalonia.Data;

public partial class Order
{
    public int Id { get; set; }

    public int? IdUser { get; set; }

    public DateTime? OrderDate { get; set; }

    public decimal? TotalAmount { get; set; }

    public virtual User? IdUserNavigation { get; set; }
}
