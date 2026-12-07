using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements.Internal;

internal class EngagementMatchupContext(IEngagementScenario scenario, EngagementParticipantSnapshot initiator, EngagementParticipantSnapshot target, 
    MatchupModifierDetails modifierDetails, float strikeDistance, ScenarioMatchupOptions options, IProbabilityRoller probabilityRoller) : IEngagementMatchupContext
{
    #region IEngagementMatchupContext

    public EngagementParticipantSnapshot Initiator => initiator;

    public EngagementParticipantSnapshot Target => target;

    public IProbabilityRoller ProbabilityRoller => probabilityRoller;

    public float StrikeDistance => strikeDistance;

    public ScenarioMatchupOptions Options => options;

    public IEngagementScenario Scenario => scenario;

    public MatchupModifierDetails ModifierDetails => modifierDetails;

    public void BeginStrike()
    {
        foreach (var modifier in ModifierDetails.AllModifiers())
        {
            modifier.BeginStrike();
        }
    }

    #endregion
}
