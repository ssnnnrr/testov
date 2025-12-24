using System;
using System.Collections.Generic;

namespace testov.Data;

public partial class Sostoyanie
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
