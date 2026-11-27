namespace OSK.Petra.Engagements.Models;

public interface IEngagementModifier
{
    ModifierRollFrequency RollFrequency { get; }

    EngagementPhase Phase { get; }

    EngagementModifierScope Scope { get; }

    EngagementModifierRollCondition Condition { get; }

    EngagementModifierPersistence Persistence { get; }

    EngagementModifierSpecification GetSpecification();
}
