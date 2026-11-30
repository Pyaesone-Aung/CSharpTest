using System;
using System.Collections.Generic;

namespace Database_EFcore_DBFirst.AppDbContextModels;

public partial class TblUser
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;
}
