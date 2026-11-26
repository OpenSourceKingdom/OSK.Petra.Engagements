using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements;

public static class EngagementSystemExtensions
{
    extension(IEngagementSystem system)
    {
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
