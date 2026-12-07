using OSK.Hexagonal.MetaData;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;

namespace OSK.Petra.Engagements.Ports;

/// <summary>
/// The entry point for running scenarios. Register it with <see cref="ServiceCollectionExtensions"/>.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// Each matchup is assessed by its own analyzer if it has one, otherwise by the scenario options' default, then the system default,
/// then <see cref="Analyzers.Standard.StandardMatchupAnalyzer"/>.
/// </item>
/// </list>
/// </remarks>
[HexagonalIntegration(HexagonalIntegrationType.LibraryProvided, HexagonalIntegrationType.ConsumerPointOfEntry)]
public interface IEngagementSystem
{
    /// <summary>
    /// Runs the scenario several times and averages the results into a prediction.
    /// </summary>
    /// <param name="scenario">The scenario to predict.</param>
    /// <param name="options">The prediction settings. When <see langword="null"/>, one sample is run with default matchup options.</param>
    /// <returns>One prediction per distinct initiator and target pair, plus the overall favor.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="scenario"/> is <see langword="null"/>.</exception>
    EngagementPrediction PredictEngagement(IEngagementScenario scenario, ScenarioPredictionOptions? options = null);

    /// <summary>
    /// Runs the scenario once and reports every matchup and strike.
    /// </summary>
    /// <param name="scenario">The scenario to resolve.</param>
    /// <param name="options">The assessment settings. When <see langword="null"/>, default matchup options are used.</param>
    /// <returns>The report of every matchup.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="scenario"/> is <see langword="null"/>.</exception>
    EngagementReport AssessEngagement(IEngagementScenario scenario, ScenarioAssessmentOptions? options = null);
}
