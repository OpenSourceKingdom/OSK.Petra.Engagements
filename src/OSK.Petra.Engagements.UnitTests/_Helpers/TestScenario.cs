using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements.UnitTests._Helpers;

internal class TestScenario : IEngagementScenario
{
    private readonly EngagementProperties _props = new EngagementProperties();
    private readonly IEnumerable<EngagementMatchup> _matchups;
    private readonly IEnumerable<IEngagementParticipant> _participants;
    private readonly IEnumerable<IEngagementModifier> _modifiers;

    public TestScenario(IEnumerable<EngagementMatchup> matchups)
    {
        var participants = new HashSet<IEngagementParticipant>();
        foreach (var m in matchups)
        {
            participants.Add(m.Initiator);
            participants.Add(m.Target);
        }
        _participants = participants;
        _modifiers = new List<IEngagementModifier>();
        _matchups = matchups;
    }

    public IEnumerable<IEngagementParticipant> Participants => _participants;
    public IEnumerable<IEngagementModifier> GlobalModifiers => _modifiers;
    public EngagementProperties ExtraProperties => _props;
    public IEngagementMatchupEnumerator CreateEnumerator() => new TestEnumerator(_matchups);
}
