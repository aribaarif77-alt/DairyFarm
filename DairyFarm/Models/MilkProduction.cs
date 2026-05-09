using System;
using System.Collections.Generic;

namespace DairyFarm.Models;

public partial class MilkProduction
{
    public int ProductionId { get; set; }

    public int? AnimalId { get; set; }

    public DateOnly? Date { get; set; }

    public decimal? Quantity { get; set; }

    public string? MilkType { get; set; }

    public string? QualityMetrics { get; set; }

    public virtual Animal? Animal { get; set; }
}
