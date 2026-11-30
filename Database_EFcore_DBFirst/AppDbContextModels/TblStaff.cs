using System;
using System.Collections.Generic;

namespace Database_EFcore_DBFirst.AppDbContextModels;

public partial class TblStaff
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
}
