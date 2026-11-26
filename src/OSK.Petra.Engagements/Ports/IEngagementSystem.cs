using OSK.Hexagonal.MetaData;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;

namespace OSK.Petra.Engagements.Ports;

[HexagonalIntegration(HexagonalIntegrationType.LibraryProvided, HexagonalIntegrationType.ConsumerPointOfEntry)]
public interface IEngagementSystem
{
    EngagementPrediction PredictEngagement(IEngagementScenario scenario, ScenarioPredictionOptions? options = null);

    EngagementReport AssessEngagement(IEngagementScenario scenario, ScenarioAssessmentOptions? options = null);
}
