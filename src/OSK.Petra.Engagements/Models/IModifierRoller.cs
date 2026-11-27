namespace OSK.Petra.Engagements.Models;

public interface IModifierRoller
{
    IEngagementModifier Modifier { get; }

    IEngagementParticipant? Holder { get; }

    float ChanceAdjustment { get; }

    float EffectiveChance { get; }

    EngagementComposition? Entity { get; }

    int RollAttempts { get; }

    int RollsSucceeded { get; }

    bool CanRoll { get; }

    void BeginStrike();

    bool TryAdjustChance(float adjustment);

    ModifierRollResult Roll(EngagementPhase phase, EngagementModifierRollCondition? condition);
}
