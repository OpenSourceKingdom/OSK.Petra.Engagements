using OSK.DataStructures;

namespace OSK.Petra.Engagements.Models;

public class MitigatorComposition : EngagementComposition
{
    public MinMax<float> ProtectionRange { get; init; }
}
