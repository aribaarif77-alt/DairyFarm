using System;
using System.Collections.Generic;

namespace DairyFarm.Models;

public partial class EmployeeSchedule
{
    public int ScheduleId { get; set; }

    public int? EmployeeId { get; set; }

    public DateOnly? Date { get; set; }

    public string? Shift { get; set; }

    public virtual Employee? Employee { get; set; }
}
