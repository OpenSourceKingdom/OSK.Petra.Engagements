using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements.UnitTests._Helpers;

public class TestAnalyzer(IList<MatchupAssessment> assessments) : IEngagementMatchupAnalyzer
{
    private int _index;

    public MatchupAssessment AssessMatchup(IEngagementMatchupContext context)
    {
        var assessment = assessments[_index];
        _index++;

        return assessment;
    }
}
