
using System;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Engagements.Models;

public class EngagementReport
{
    #region Variables

    public IReadOnlyCollection<MatchupAssessment> Assessments { get; init; } = [];

    #endregion

    #region Api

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
