using OSK.DataStructures;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class DamageSourceComposition: EngagementComposition
{
    public MinMax<float> StrikeRange { get; set; }

    public MinMax<float> DamageRange { get; set; }

    public MinMax<float> CriticalMultiplier { get; set; }

    public float CriticalChance { get; set; }
}
