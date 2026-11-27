using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements.Models;

public interface IEngagementMatchupContext
{
    IEngagementScenario Scenario { get; }

    IProbabilityRoller ProbabilityRoller { get; }

    EngagementParticipantSnapshot Initiator { get; }

    EngagementParticipantSnapshot Target { get; }

    float StrikeDistance { get; }

    MatchupModifierDetails ModifierDetails { get; }

    ScenarioMatchupOptions Options { get; }

    void BeginStrike();
}
 