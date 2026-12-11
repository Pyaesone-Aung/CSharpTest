using System;
using System.Collections.Generic;

namespace Database_EFCore.AppDbContextModels;

public partial class TblUser
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;
}
