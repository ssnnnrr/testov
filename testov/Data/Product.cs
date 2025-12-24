using System;
using System.Collections.Generic;

namespace testov.Data;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public decimal? Cost { get; set; }

    public int? IdSostoyanie { get; set; }

    public virtual Sostoyanie? IdSostoyanieNavigation { get; set; }
}
