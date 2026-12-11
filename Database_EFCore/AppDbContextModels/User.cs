using System;
using System.Collections.Generic;

namespace Database_EFCore.AppDbContextModels;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;
}
