using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.RNG.Seeded;
using System;
using System.Collections.Generic;
using System.Linq;
using OSK.Petra.Engagements.Analyzers.Standard;

namespace OSK.Petra.Engagements.Internal.Services;

internal class EngagementSystem(IOptions<EngagementSystemOptions> options, IServiceProvider services) : IEngagementSystem
{
    #region IEngagementSystem

    public EngagementReport AssessEngagement(IEngagementScenario scenario, ScenarioAssessmentOptions? options = null)
    {
        if (scenario is null)
        {
            throw new ArgumentNullException(nameof(scenario));
        }

        var assessments = new List<MatchupAssessment>();
        IterateMatchups(scenario, 1, options?.MatchupOptions, (analyzer, context) =>
        {
            var assessment = analyzer.AssessMatchup(context);
            assessments.Add(assessment);
        });

        return new()
        {
            Assessments = assessments
        };
    }

    public EngagementPrediction PredictEngagement(IEngagementScenario scenario, ScenarioPredictionOptions? options = null)
    {
        if (scenario is null)
        {
            throw new ArgumentNullException(nameof(scenario));
        }

        var sampleAmount = options?.SampleAmount ?? 1;

        var predictionSampleLookup = new Dictionary<(IEngagementParticipant Initiator, IEngagementParticipant Target), List<MatchupPrediction>>();
        IterateMatchups(scenario, sampleAmount, options?.MatchupOptions, (analyzer, context) =>
        {
            var assessment = analyzer.AssessMatchup(context);

            var key = (context.Initiator.Participant, context.Target.Participant);

            if (!predictionSampleLookup.TryGetValue(key, out var matchupPredictions))
            {
                matchupPredictions = [];
                predictionSampleLookup[key] = matchupPredictions;
            }

            matchupPredictions.Add(GetPrediction(assessment));
        });

        var predictions = predictionSampleLookup.Select(kvp =>
        {
            var samples = kvp.Value;
            var valid = samples.Where(p => p.Validation.IsValid).ToList();
            var first = samples[0];

            if (valid.Count == 0)
            {
                return new MatchupPrediction
                {
                    Initiator = first.Initiator,
                    Target = first.Target,
                    Validation = first.Validation,
                    Favor = new() { Score = 0, Probability = EngagementProbability.Neutral }
                };
            }

            var score = valid.Average(p => p.Favor.Score);

            return new MatchupPrediction
            {
                Initiator = first.Initiator,
                Target = first.Target,
                Validation = valid[0].Validation,
                EstimatedDamageToInitiator = valid.Average(p => p.EstimatedDamageToInitiator),
                EstimatedDamageToTarget = valid.Average(p => p.EstimatedDamageToTarget),
                Favor = new() { Score = score, Probability = ToProbability(score) }
            };
        }).ToArray();

        var aggregateFavor = predictions.Length is 0
            ? 0
            : predictions.Sum(p => p.Favor.Score) / predictions.Length;

        return new()
        {
            Favor = new()
            {
                Score = aggregateFavor,
                Probability = ToProbability(aggregateFavor)
            },
            Predictions = predictions
        };
    }

    #endregion

    #region Helpers

    private MatchupPrediction GetPrediction(MatchupAssessment assessment)
    {
        if (!assessment.Validation.IsValid)
        {
            return new()
            {
                Initiator = assessment.Initiator,
                Target = assessment.Target,
                Validation = assessment.Validation,
                Favor = new() { Score = 0, Probability = EngagementProbability.Neutral }
            };
        }

        var maxFavorPerStrike = 2;
        var damageToTarget = 0f;
        var damageToInitiator = 0f;
        var favorSum = 0f;

        foreach (var strike in assessment.StrikeAssessments)
        {
            var byInitiator = ReferenceEquals(strike.Striker, assessment.Initiator);
            var favor = GetFavor(strike.Classification);

            if (byInitiator)
            {
                damageToTarget += strike.TrueDamage;
                favorSum += favor;
            }
            else
            {
                damageToInitiator += strike.TrueDamage;
                favorSum -= favor;
            }
        }

        var count = assessment.StrikeAssessments.Count;
        var score = count == 0 ? 0f : favorSum / (count * maxFavorPerStrike);

        return new()
        {
            Validation = assessment.Validation,
            Initiator = assessment.Initiator,
            Target = assessment.Target,
            Favor = new()
            {
                Score = score,
                Probability = ToProbability(score)
            },
            EstimatedDamageToInitiator = damageToInitiator,
            EstimatedDamageToTarget = damageToTarget
        };
    }

    private int GetFavor(StrikeClassification classification)
        => classification switch
        {
            StrikeClassification.Mitigated => -2,
            StrikeClassification.Ineffective => -1,
            StrikeClassification.Normal => 0,
            StrikeClassification.Effective => 1,
            StrikeClassification.OverMatch => 2,

            _ => throw new InvalidOperationException($"The classification {classification} does not have a favor mapping.")
        };

    private EngagementProbability ToProbability(float score) => score switch
    {
        <= -0.75f => EngagementProbability.TargetOverMatch,
        <= -0.40f => EngagementProbability.FavorsTarget,
        < -0.10f => EngagementProbability.LeansTarget,
        <= 0.10f => EngagementProbability.Neutral,
        < 0.40f => EngagementProbability.LeansInitiator,
        < 0.75f => EngagementProbability.FavorsInitiator,
        _ => EngagementProbability.InitiatorOverMatch
    };

    private void IterateMatchups(IEngagementScenario scenario, long sampleAmount, ScenarioMatchupOptions? matchupOptions, Action<IEngagementMatchupAnalyzer, EngagementMatchupContext> action)
    {
        matchupOptions ??= new();
        var analyzerType = matchupOptions?.DefaultMatchupAnalyzerType ?? options.Value?.DefaultMatchupAnalyzerType ?? typeof(StandardMatchupAnalyzer);

        var scenarioAnalyzer = (IEngagementMatchupAnalyzer)ActivatorUtilities.CreateInstance(services, analyzerType);

        var probabilityProvider = matchupOptions?.ProbabilityProvider ?? ProbabilityProvider.FromGenerator(new SeededRandomNumberGenerator());

        var generation = 0;

        var engagementContext = new EngagementContext(scenario, probabilityProvider);

        while (generation < sampleAmount)
        {
            probabilityProvider.UpdateGeneration(generation);

            var modifierHandler = new ModifierRollerManager(engagementContext, engagementContext.ParticipantSnapshots, probabilityProvider);
            var enumerator = scenario.CreateEnumerator();

            while (enumerator.TryGetNextMatchup(engagementContext, out var matchup))
            {
                var analyzer = matchup.Value.AnalyzerType is null
                    ? scenarioAnalyzer
                    : (IEngagementMatchupAnalyzer)ActivatorUtilities.CreateInstance(services, matchup.Value.AnalyzerType);

                var matchupModifierDetails = modifierHandler.GetMatchupModifierDetails(matchup.Value.Initiator, matchup.Value.Target);
                var matchupContext = new EngagementMatchupContext(scenario, engagementContext.GetParticipantSnapshot(matchup.Value.Initiator), 
                    engagementContext.GetParticipantSnapshot(matchup.Value.Target), matchupModifierDetails, matchup.Value.Distance, matchupOptions, probabilityProvider.Roller!);
                action(analyzer, matchupContext);

                modifierHandler.EndMatchup();
            }

            generation++;
        }
    }

    #endregion
}
