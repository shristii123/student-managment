using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentCRUD.Models;

public partial class Guardian
{
    internal int studentId;

    public int GuardianId { get; set; }

    public int StudentId { get; set; }
    [Required(ErrorMessage = "Guardian Name is required.")]
    public string GuardianName { get; set; } = null!;
    [Required(ErrorMessage = "Contact Number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string ContactNumber { get; set; } = null!;
    [Required(ErrorMessage = "Relationship is required.")]
    public string Relationship { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
