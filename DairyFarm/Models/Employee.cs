using System;
using System.Collections.Generic;

namespace DairyFarm.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string? Name { get; set; }

    public string? Role { get; set; }

    public DateOnly? HireDate { get; set; }

    public string? Shift { get; set; }

    public virtual ICollection<EmployeeSchedule> EmployeeSchedules { get; set; } = new List<EmployeeSchedule>();
}
