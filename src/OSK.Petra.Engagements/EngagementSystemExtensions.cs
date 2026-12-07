using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements;

/// <summary>
/// Overloads that build the scenario inline instead of requiring an <see cref="IEngagementScenario"/> implementation.
/// </summary>
public static class EngagementSystemExtensions
{
    extension(IEngagementSystem system)
    {
        /// <summary>
        /// Builds a scenario with <paramref name="configuration"/> and predicts its outcome.
        /// </summary>
        /// <param name="configuration">
        /// Adds the matchups and modifiers. It must also choose an enumerator, for example with
        /// <see cref="EngagementScenarioCreatorExtensions.WithFixedEnumeration(IEngagementScenarioCreator)"/>.
        /// </param>
        /// <param name="options">The prediction options. See <see cref="IEngagementSystem.PredictEngagement(IEngagementScenario, ScenarioPredictionOptions?)"/>.</param>
        /// <returns>The prediction for the built scenario.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configuration"/> is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="configuration"/> did not choose an enumerator.</exception>
        public EngagementPrediction PredictEngagement(Action<IEngagementScenarioCreator> configuration, ScenarioPredictionOptions? options = null)
        {
            if (configuration is null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            var creator = new EngagementScenarioCreator();
            configuration(creator);

            return system.PredictEngagement(creator.Build(), options);
        }

        /// <summary>
        /// Builds a scenario with <paramref name="configuration"/> and resolves it once.
        /// </summary>
        /// <param name="configuration">
        /// Adds the matchups and modifiers. It must also choose an enumerator, for example with
        /// <see cref="EngagementScenarioCreatorExtensions.WithFixedEnumeration(IEngagementScenarioCreator)"/>.
        /// </param>
        /// <param name="options">The assessment options. See <see cref="IEngagementSystem.AssessEngagement(IEngagementScenario, ScenarioAssessmentOptions?)"/>.</param>
        /// <returns>The report for the built scenario.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configuration"/> is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="configuration"/> did not choose an enumerator.</exception>
        public EngagementReport AssessEngagement(Action<IEngagementScenarioCreator> configuration, ScenarioAssessmentOptions? options = null)
        {
            if (configuration is null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            var creator = new EngagementScenarioCreator();
            configuration(creator);

            return system.AssessEngagement(creator.Build(), options);
        }
    }
}
