using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Internal;

internal class EngagementMatchupContext(IEngagementScenario scenario, EngagementParticipant initiator, EngagementParticipant target, MatchupModifierDetails modifierDetails, float strikeDistance, 
    ScenarioMatchupOptions options, IProbabilityRoller probabilityRoller) : IEngagementMatchupContext
{
    #region IEngagementMatchupContext

    public EngagementParticipant Initiator => initiator;

    public EngagementParticipant Target => target;

    public IProbabilityRoller ProbabilityRoller => probabilityRoller;

    public float StrikeDistance => strikeDistance;

    public ScenarioMatchupOptions Options => options;

    public IEngagementScenario Scenario => scenario;

    public MatchupModifierDetails ModifierDetails => modifierDetails;

    public void BeginStrike()
    {
        foreach (var modifier in ModifierDetails.AllModiifers())
        {
            modifier.BeginStrike();
        }
    }

    public void AddDamageSource(EngagementParticipant participant, DamageSource source)
    {
        throw new System.NotImplementedException();
    }

    public void AddMitigator(EngagementParticipant participant, DamageMitigator mitigator)
    {
        throw new System.NotImplementedException();
    }

    #endregion
}
