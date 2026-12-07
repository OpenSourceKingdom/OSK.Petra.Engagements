using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;

namespace OSK.Petra.Engagements.UnitTests._Helpers;

public class TestAnalyzer(IList<MatchupAssessment> assessments) : IEngagementMatchupAnalyzer
{
    // The engagement system creates a new analyzer per matchup, so progress is tracked by consuming the shared list rather than an instance index
    public MatchupAssessment AssessMatchup(IEngagementMatchupContext context)
    {
        var assessment = assessments[0];
        assessments.RemoveAt(0);

        return assessment;
    }
}
