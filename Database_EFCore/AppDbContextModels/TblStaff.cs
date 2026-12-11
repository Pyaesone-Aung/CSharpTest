using System;
using System.Collections.Generic;

namespace Database_EFCore.AppDbContextModels;

public partial class TblStaff
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
}
