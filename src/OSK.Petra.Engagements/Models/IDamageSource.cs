namespace OSK.Petra.Engagements.Models;

public interface IDamageSource
{
    string TypeId { get; }

    DamageSourceComposition GetComposition();
}
