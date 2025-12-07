using System;
using System.Collections.Generic;

namespace StudentCRUD.Models;

public partial class Mark
{
    public int MarkId { get; set; }

    public int StudentId { get; set; }

    public string SubjectName { get; set; } = null!;

    public string? ExamName { get; set; }

    public decimal? MarksObtained { get; set; }

    public virtual Student Student { get; set; } = null!;
}
