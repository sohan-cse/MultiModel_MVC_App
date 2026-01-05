using System;
using System.Collections.Generic;

namespace MultiModel_MVC_App.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string StudentName { get; set; } = null!;

    public string StudentGender { get; set; } = null!;

    public DateOnly StudentDob { get; set; }

    public string StudentPhone { get; set; } = null!;

    public int? CourseId { get; set; }

    public virtual Course? Course { get; set; }

    public virtual ICollection<Fee> Fees { get; set; } = new List<Fee>();
}
