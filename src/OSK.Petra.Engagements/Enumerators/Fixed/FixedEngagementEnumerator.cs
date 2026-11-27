using OSK.Petra.Engagements.Models;
using System.Diagnostics.CodeAnalysis;

namespace OSK.Petra.Engagements.Enumerators.Fixed;

internal class FixedEngagementEnumerator(EngagementMatchup[] matchups) : IEngagementMatchupEnumerator
{
    #region Variables

    private int _index;

    #endregion

    #region IEngagementMatchupEnumerator

    public bool TryGetNextMatchup(IEngagementContext context, [NotNullWhen(true)] out EngagementMatchup? matchup)
    {
        if (_index >= matchups.Length)
        {
            matchup = null;
            return false;
        }

        matchup = matchups[_index];
        _index++;

        return true;
    }

    #endregion
}
