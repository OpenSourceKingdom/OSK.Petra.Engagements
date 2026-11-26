namespace OSK.Petra.Engagements.Models;

public interface IModifierRoller
{
    EngagementModifier Modifier { get; }

    EngagementParticipant? Holder { get; }

    float ChanceAdjustment { get; }

    float EffectiveChance { get; }

    object? Entity { get; }

    int RollAttempts { get; }

    int RollsSucceeded { get; }

    bool CanRoll { get; }

    void BeginStrike();

    bool TryAdjustChance(float adjustment);

    ModifierRollResult Roll(EngagementPhase phase, EngagementModifierRollCondition? condition);
}
