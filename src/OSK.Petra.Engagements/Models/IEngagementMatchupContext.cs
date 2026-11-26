using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public interface IEngagementMatchupContext
{
    IEngagementScenario Scenario { get; }

    IProbabilityRoller ProbabilityRoller { get; }

    EngagementParticipant Initiator { get; }

    EngagementParticipant Target { get; }

    float StrikeDistance { get; }

    MatchupModifierDetails ModifierDetails { get; }

    ScenarioMatchupOptions Options { get; }

    void BeginStrike();

    void AddDamageSource(EngagementParticipant participant, DamageSource source);

    void AddMitigator(EngagementParticipant participant, DamageMitigator mitigator);
}
 