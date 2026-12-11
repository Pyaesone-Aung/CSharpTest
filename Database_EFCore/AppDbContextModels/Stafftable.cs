using System;
using System.Collections.Generic;

namespace Database_EFCore.AppDbContextModels;

public partial class Stafftable
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
}
