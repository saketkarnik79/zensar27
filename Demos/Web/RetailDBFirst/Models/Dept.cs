using System;
using System.Collections.Generic;

namespace RetailDBFirst.Models;

public partial class Dept
{
    public int DeptNo { get; set; }

    public string Dname { get; set; } = null!;

    public string? Location { get; set; }
}
