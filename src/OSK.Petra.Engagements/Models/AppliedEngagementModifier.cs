namespace OSK.Petra.Engagements.Models;

public class AppliedEngagementModifier(EngagementModifier modifier, EngagementParticipant? holder = null)
{
    public EngagementParticipant? Holder { get; } = holder;

    public EngagementModifier Modifier { get; } = modifier;

    public int UsageAttempts { get; set; }

    public int AppliedCount { get; set; }
}
