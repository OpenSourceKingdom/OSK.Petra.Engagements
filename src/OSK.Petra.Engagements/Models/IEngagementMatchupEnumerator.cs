using System.Diagnostics.CodeAnalysis;

namespace OSK.Petra.Engagements.Models;

public interface IEngagementMatchupEnumerator
{
    bool TryGetNextMatchup(IEngagementContext context, [NotNullWhen(true)] out EngagementMatchup? matchup);
}
