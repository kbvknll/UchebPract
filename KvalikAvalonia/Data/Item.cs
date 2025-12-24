using System;
using System.Collections.Generic;

namespace KvalikAvalonia.Data;

public partial class Item
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int? IdUser { get; set; }

    public virtual ICollection<Busket> Buskets { get; set; } = new List<Busket>();

    public virtual User? IdUserNavigation { get; set; }
}
