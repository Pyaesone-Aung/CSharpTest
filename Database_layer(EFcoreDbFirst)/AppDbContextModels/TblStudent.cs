using System;
using System.Collections.Generic;

namespace Database_layer_EFcoreDbFirst_.AppDbContextModels;

public partial class TblStudent
{
    public int StudentId { get; set; }

    public string StudentName { get; set; } = null!;

    public string FatherName { get; set; } = null!;

    public string StudentNo { get; set; } = null!;

    public string? Email { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string MobileNo { get; set; } = null!;

    public bool IsDelete { get; set; }
}
