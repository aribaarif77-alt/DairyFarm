using System;
using System.Collections.Generic;

namespace DairyFarm.Models;

public partial class Animal
{
    public int AnimalId { get; set; }

    public string? TagNumber { get; set; }

    public string? Breed { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string? HealthStatus { get; set; }

    public DateOnly? LastVetCheck { get; set; }

    public virtual ICollection<MilkProduction> MilkProductions { get; set; } = new List<MilkProduction>();

    public virtual ICollection<PregnancyHistory> PregnancyHistories { get; set; } = new List<PregnancyHistory>();
}
