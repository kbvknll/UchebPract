using System;
using System.Collections.Generic;

namespace KvalikAvalonia.Data;

public partial class Busket
{
    public int Id { get; set; }

    public int IdUser { get; set; }

    public int IdItem { get; set; }

    public virtual Item IdItemNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;
}
