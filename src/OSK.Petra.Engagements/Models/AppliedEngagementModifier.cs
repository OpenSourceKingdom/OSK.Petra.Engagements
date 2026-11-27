namespace OSK.Petra.Engagements.Models;

public class AppliedEngagementModifier(IEngagementModifier modifier, IEngagementParticipant? holder = null)
{
    public IEngagementParticipant? Holder { get; } = holder;

    public IEngagementModifier Modifier { get; } = modifier;

    public int UsageAttempts { get; set; }

    public int AppliedCount { get; set; }
}
