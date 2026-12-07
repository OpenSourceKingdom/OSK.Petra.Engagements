using System.Diagnostics.CodeAnalysis;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Decides which matchup runs next in a scenario, and when the scenario ends.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>A new enumerator is created for every sample, so it may keep its own position state.</item>
/// </list>
/// </remarks>
public interface IEngagementMatchupEnumerator
{
    /// <summary>
    /// Gets the next matchup to run.
    /// </summary>
    /// <param name="context">The state of the running engagement.</param>
    /// <param name="matchup">The next matchup, or <see langword="null"/> when there are none left.</param>
    /// <returns><see langword="true"/> if a matchup was returned; <see langword="false"/> to end the scenario.</returns>
    bool TryGetNextMatchup(IEngagementContext context, [NotNullWhen(true)] out EngagementMatchup? matchup);
}
