using System;
using System.Collections.Generic;

namespace StudentCRUD.Models;

public partial class TblStudent
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Gender { get; set; }

    public int? Age { get; set; }
}
