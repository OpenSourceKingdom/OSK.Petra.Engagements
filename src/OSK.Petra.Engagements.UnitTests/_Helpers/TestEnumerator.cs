using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests._Helpers;

internal class TestEnumerator : IEngagementMatchupEnumerator
{
    private readonly List<EngagementMatchup> _matchups;
    private int _index;
    public TestEnumerator(IEnumerable<EngagementMatchup> matchups)
    {
        _matchups = new List<EngagementMatchup>(matchups);
        _index = 0;
    }

    public bool TryGetNextMatchup(IEngagementContext context, out EngagementMatchup? matchup)
    {
        if (_index < _matchups.Count)
        {
            matchup = _matchups[_index++];
            return true;
        }
        matchup = null;
        return false;
    }
}
