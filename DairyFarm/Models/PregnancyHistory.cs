using System;
using System.Collections.Generic;

namespace DairyFarm.Models;

public partial class PregnancyHistory
{
    public int PregnancyId { get; set; }

    public int? AnimalId { get; set; }

    public DateOnly? PregnancyStartDate { get; set; }

    public DateOnly? PregnancyEndDate { get; set; }

    public string? Outcome { get; set; }

    public int? OffspringCount { get; set; }

    public virtual Animal? Animal { get; set; }
}
