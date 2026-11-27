namespace OSK.Petra.Engagements.Models;

public interface IDamageMitigator
{
    string TypeId { get; }

    MitigatorComposition GetComposition();
}
