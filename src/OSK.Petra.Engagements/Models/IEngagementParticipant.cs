namespace OSK.Petra.Engagements.Models;

public interface IEngagementParticipant
{
    int OwnerId { get; }

    int? TeamId { get; }

    EngagementParticipantComposition GetComposition();
}
