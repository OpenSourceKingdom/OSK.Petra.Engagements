
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// The result of resolving a scenario once with <see cref="Ports.IEngagementSystem.AssessEngagement"/>.
/// </summary>
public class EngagementReport
{
    #region Variables

    /// <summary>
    /// One assessment per matchup, in the order the enumerator produced them.
    /// </summary>
    public IReadOnlyCollection<MatchupAssessment> Assessments { get; init; } = [];

    #endregion

    #region Api

    /// <summary>
    /// Runs <paramref name="action"/> on every strike in every assessment, in order.
    /// </summary>
    /// <param name="action">The action to run on each strike.</param>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
    public void ForEachStrike(Action<StrikeAssessment> action)
    {
        if (action is null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        foreach (var strike in Assessments.SelectMany(assessment => assessment.StrikeAssessments))
        {
            action(strike);
        }
    }

    #endregion
}
