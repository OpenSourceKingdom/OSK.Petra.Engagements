using Moq;
using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Analyzers.Standard;
using OSK.Petra.Engagements.Ports;
using Microsoft.Extensions.Options;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.UnitTests._Helpers;

namespace OSK.Petra.Engagements.UnitTests.Internal.Services;

public class EngagementSystemTests
{
    #region Variables

    private readonly Mock<IServiceProvider> _mockServiceProvider;
    private readonly Mock<IDamageEvaluator> _mockEvaluator;

    private readonly EngagementSystem _system;

    #endregion

    #region Constructors

    public EngagementSystemTests()
    {
        var options = new Mock<IOptions<EngagementSystemOptions>>();
        _mockEvaluator = new();
        _mockServiceProvider = new Mock<IServiceProvider>();
        _mockServiceProvider.Setup(m => m.GetService(It.Is<Type>(t => t == typeof(IDamageEvaluator))))
            .Returns(_mockEvaluator.Object);

        _system = new EngagementSystem(options.Object, _mockServiceProvider.Object);
    }

    #endregion

    #region AssessEngagement

    [Fact]
    public void AssessEngagement_NullScenario_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        var ex = Assert.Throws<ArgumentNullException>(() => _system.AssessEngagement(null!));
    }

    [Fact]
    public void AssessEngagement_EmptyMatchups_ReturnsEmptyReport()
    {
        // Arrange
        var scenario = new TestScenario(new List<EngagementMatchup>());

        // Act
        var report = _system.AssessEngagement(scenario, new ScenarioAssessmentOptions());

        // Assert
        Assert.Empty(report.Assessments);
    }

    [Fact]
    public void AssessEngagement_ValidMatchup_CallsAnalyzer()
    {
        // Arrange
        var initiator = new Mock<IEngagementParticipant>();
        initiator.Setup(m => m.GetComposition())
            .Returns(new EngagementParticipantComposition());

        var target = new Mock<IEngagementParticipant>();
        target.Setup(m => m.GetComposition())
            .Returns(new EngagementParticipantComposition());

        var matchup = new EngagementMatchup(initiator.Object, target.Object, 10f);
        var scenario = new TestScenario(new List<EngagementMatchup>{matchup});

        // Act
        var report = _system.AssessEngagement(scenario, new ScenarioAssessmentOptions());

        // Assert
        Assert.Single(report.Assessments);
    }

    #endregion
     
    #region PredictEngagement

    [Fact]
    public void PredictEngagement_NullScenario_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _system.PredictEngagement(null!));
    }

    [Fact]
    public void PredictEngagement_MultipleSamples_AllInvalid_ReturnsNeutralFavor()
    {
        // Arrange
        var initiator = new Mock<IEngagementParticipant>();
        initiator.Setup(m => m.GetComposition())
            .Returns(new EngagementParticipantComposition());

        var target = new Mock<IEngagementParticipant>();
        target.Setup(m => m.GetComposition())
            .Returns(new EngagementParticipantComposition());

        var matchup = new EngagementMatchup(initiator.Object, target.Object, 10f);
        var scenario = new TestScenario(new List<EngagementMatchup>{matchup});

        var analyzerMock = new Mock<IEngagementMatchupAnalyzer>();
        var invalidAssessment = new MatchupAssessment
        {
            Validation = new MatchupValidation(MatchupStatus.InvalidMatchup),
            Initiator = initiator.Object,
            Target = target.Object
        };
        analyzerMock.Setup(a => a.AssessMatchup(It.IsAny<IEngagementMatchupContext>()))
                    .Returns(invalidAssessment);

        _mockServiceProvider.Setup(sp => sp.GetService(typeof(StandardMatchupAnalyzer))).Returns(analyzerMock.Object);

        // Act
        var prediction = _system.PredictEngagement(scenario, new ScenarioPredictionOptions 
        { 
            SampleAmount = 3,
            MatchupOptions = new()
        });

        // Assert
        Assert.Single(prediction.Predictions);
        foreach (var p in prediction.Predictions)
        {
            Assert.Equal(EngagementProbability.Neutral, p.Favor.Probability);
            Assert.Equal(0f, p.Favor.Score);
        }
        Assert.Equal(EngagementProbability.Neutral, prediction.Favor.Probability);
        Assert.Equal(0f, prediction.Favor.Score);
    }

    [Fact]
    public void PredictEngagement_ValidAssessment_AggregatesScores()
    {
        // Arrange
        var mockSource = new Mock<IDamageSource>();
        mockSource.Setup(m => m.GetComposition())
            .Returns(new DamageSourceComposition()
            {
                StrikeRange = new(10)
            });

        var initiator = new Mock<IEngagementParticipant>();
        initiator.Setup(m => m.GetComposition())
            .Returns(new EngagementParticipantComposition()
            {
                DamageSources = [mockSource.Object]
            });

        var target = new Mock<IEngagementParticipant>();
        target.Setup(m => m.GetComposition())
            .Returns(new EngagementParticipantComposition());

        var matchup = new EngagementMatchup(initiator.Object, target.Object, 10f);
        var scenario = new TestScenario(new List<EngagementMatchup>{matchup});

        // Positive assessment with strikes: Effective hit (+favor) by initiator + Normal return (no change)
        var positiveAssessment = new MatchupAssessment
        {
            Validation = new MatchupValidation(MatchupStatus.Valid),
            StrikeAssessments = new List<StrikeAssessment>
            {
                new() { Striker = initiator.Object, Target = target.Object, Classification = StrikeClassification.Effective, TrueDamage = 20f, Impact = default! },
                new() { Striker = target.Object, Target = initiator.Object, Classification = StrikeClassification.Normal, TrueDamage = 5f, Impact = default! }
            },
            Initiator = initiator.Object,
            Target = target.Object
        };

        _mockServiceProvider.Setup(m => m.GetService(It.Is<Type>(t => t == typeof(IList<MatchupAssessment>))))
            .Returns(new List<MatchupAssessment>() { positiveAssessment,
            new MatchupAssessment { Validation = new MatchupValidation(MatchupStatus.InvalidMatchup), Initiator = initiator.Object, Target = target.Object },
            positiveAssessment });

        // Act
        var prediction = _system.PredictEngagement(scenario, new ScenarioPredictionOptions { SampleAmount = 3, MatchupOptions = new ScenarioMatchupOptions().WithAnalyzer<TestAnalyzer>() });

        // Assert
        // With alternating: samples 1 & 3 produce positiveAssessment(score=0.25), sample 2 produces invalid(0)
        // Valid.Average() for the single matchup => (0.25 + 0.25)/2 = 0.25 -> LeansInitiator (-0.10 to 0.40 range)
        Assert.Single(prediction.Predictions);
        var pred = prediction.Predictions.First();

        Assert.Equal(0.25f, pred.Favor.Score);
        Assert.Equal(EngagementProbability.LeansInitiator, pred.Favor.Probability);

        // Aggregate equals the single matchup score for one matchup
        Assert.Equal(pred.Favor.Score, prediction.Favor.Score);
    }

    #endregion
}
