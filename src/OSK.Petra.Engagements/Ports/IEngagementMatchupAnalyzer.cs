using OSK.Hexagonal.MetaData;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.Ports;

[HexagonalIntegration(HexagonalIntegrationType.LibraryProvided, HexagonalIntegrationType.ConsumerOptional)]
public interface IEngagementMatchupAnalyzer
{
    MatchupAssessment AssessMatchup(IEngagementMatchupContext context);
}
