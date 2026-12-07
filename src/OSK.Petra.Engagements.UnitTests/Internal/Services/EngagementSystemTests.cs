using Moq;
using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using Microsoft.Extensions.Options;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.UnitTests._Helpers;

namespace OSK.Petra.Engagements.UnitTests.Internal.Services;

public class EngagementSystemTests
{
    #region Variables

    private readonly Mock<IOptions<EngagementSystemOptions>> _mockOptions;
    private readonly Mock<IServiceProvider> _mockServiceProvider;
    private readonly Mock<IDamageEvaluator> _mockEvaluator;

    private readonly EngagementSystem _system;

    #endregion

    #region Constructors

    public EngagementSystemTests()
    {
        _mockOptions = new Mock<IOptions<EngagementSystemOptions>>();
        _mockEvaluator = new();
        _mockServiceProvider = new Mock<IServiceProvider>();
        _mockServiceProvider.Setup(m => m.GetService(It.Is<Type>(t => t == typeof(IDamageEvaluator))))
            .Returns(_mockEvaluator.Object);

        _system = new EngagementSystem(_mockOptions.Object, _mockServiceProvider.Object);
    }

    #endregion

    #region AssessEngagement

    [Fact]
    public void AssessEngagement_NullScenario_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _system.AssessEngagement(null!));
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
    public void AssessEngagement_ValidMatchup_ReturnsValidAssessmentForMatchup()
    {
        // Arrange
        var initiator = new EngagementParticipant(1, [CreateDamageSource()]);
        var target = new EngagementParticipant(2, Array.Empty<IDamageMitigator>());
        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var report = _system.AssessEngagement(scenario, CreateStandardAssessmentOptions());

        // Assert
        var assessment = Assert.Single(report.Assessments);
        Assert.True(assessment.Validation.IsValid);
        Assert.Same(initiator, assessment.Initiator);
        Assert.Same(target, assessment.Target);
        Assert.Single(assessment.StrikeAssessments);
    }

    [Fact]
    public void AssessEngagement_MatchupAnalyzerOverride_UsesMatchupAnalyzer()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        var expected = CreateAssessment(initiator, target);
        SetupTestAnalyzerAssessments(expected);

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f).WithAnalyzer<TestAnalyzer>()]);

        // Act
        var report = _system.AssessEngagement(scenario);

        // Assert
        Assert.Same(expected, Assert.Single(report.Assessments));
    }

    [Fact]
    public void AssessEngagement_MatchupOptionsAnalyzer_UsesConfiguredAnalyzer()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        var expected = CreateAssessment(initiator, target);
        SetupTestAnalyzerAssessments(expected);

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var report = _system.AssessEngagement(scenario, new ScenarioAssessmentOptions
        {
            MatchupOptions = new ScenarioMatchupOptions().WithAnalyzer<TestAnalyzer>()
        });

        // Assert
        Assert.Same(expected, Assert.Single(report.Assessments));
    }

    [Fact]
    public void AssessEngagement_SystemOptionsAnalyzer_UsesConfiguredAnalyzer()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        var expected = CreateAssessment(initiator, target);
        SetupTestAnalyzerAssessments(expected);
        SetupSystemDefaultAnalyzer();

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var report = _system.AssessEngagement(scenario);

        // Assert
        Assert.Same(expected, Assert.Single(report.Assessments));
    }

    [Theory]
    [InlineData(EngagementModifierScope.Participant, false, true)]
    [InlineData(EngagementModifierScope.Participant, true, false)]
    [InlineData(EngagementModifierScope.Owner, false, true)]
    [InlineData(EngagementModifierScope.Owner, true, false)]
    [InlineData(EngagementModifierScope.Team, false, true)]
    [InlineData(EngagementModifierScope.Team, true, false)]
    [InlineData(EngagementModifierScope.Adversary, true, true)]
    [InlineData(EngagementModifierScope.Adversary, false, false)]
    [InlineData(EngagementModifierScope.Enemy, true, true)]
    [InlineData(EngagementModifierScope.Enemy, false, false)]
    public void AssessEngagement_ParticipantModifierScope_AppliesToInitiatorOnlyWhenInScope(EngagementModifierScope scope, bool heldByTarget,
        bool expectedApplied)
    {
        // Arrange
        var modifier = CreateModifier(scope, EngagementPhase.Start, EngagementModifierPersistence.None);
        IEngagementModifier[] initiatorModifiers = heldByTarget ? [] : [modifier.Object];
        IEngagementModifier[] targetModifiers = heldByTarget ? [modifier.Object] : [];

        var initiator = new EngagementParticipant(1, [CreateDamageSource()], initiatorModifiers);
        var target = new EngagementParticipant(2, Array.Empty<IDamageMitigator>(), targetModifiers);
        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var report = _system.AssessEngagement(scenario, CreateStandardAssessmentOptions());

        // Assert
        var assessment = Assert.Single(report.Assessments);
        Assert.True(assessment.Validation.IsValid);
        Assert.Equal(expectedApplied, assessment.ModifiersAppliedToInitiator.Any(m => m.Modifier == modifier.Object));
    }

    [Fact]
    public void AssessEngagement_EntityModifierOnDamageSource_AppliesToStrikeImpact()
    {
        // Arrange
        var modifier = CreateModifier(EngagementModifierScope.Entity, EngagementPhase.Strike, EngagementModifierPersistence.None);
        modifier.SetupGet(m => m.Condition).Returns(EngagementModifierRollCondition.OnStrike);

        var initiator = new EngagementParticipant(1, [CreateDamageSource(modifier.Object)]);
        var target = new EngagementParticipant(2, Array.Empty<IDamageMitigator>());
        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var report = _system.AssessEngagement(scenario, CreateStandardAssessmentOptions());

        // Assert
        var strike = Assert.Single(Assert.Single(report.Assessments).StrikeAssessments);
        Assert.Contains(strike.Impact.AppliedModifiers, m => m.Modifier == modifier.Object);
    }

    [Fact]
    public void AssessEngagement_GlobalMatchupModifier_ModifiesEachMatchup()
    {
        // Arrange
        var modifier = new Mock<IEngagementMatchupModifier>();
        modifier.SetupGet(m => m.Scope).Returns(EngagementModifierScope.Global);
        modifier.SetupGet(m => m.Phase).Returns(EngagementPhase.Start);
        modifier.SetupGet(m => m.Condition).Returns(EngagementModifierRollCondition.Always);
        modifier.Setup(m => m.GetSpecification()).Returns(new EngagementModifierSpecification());

        var initiator = new EngagementParticipant(1, [CreateDamageSource()]);
        var target = new EngagementParticipant(2, Array.Empty<IDamageMitigator>());
        var creator = new EngagementScenarioCreator();
        creator.WithFixedEnumeration()
            .WithMatchup(new EngagementMatchup(initiator, target, 0f))
            .WithMatchup(new EngagementMatchup(initiator, target, 0f))
            .WithGlobalModifier(modifier.Object);
        var scenario = creator.Build();

        // Act
        _system.AssessEngagement(scenario, CreateStandardAssessmentOptions());

        // Assert
        modifier.Verify(m => m.Modify(It.IsAny<IEngagementMatchupContext>()), Times.Exactly(2));
    }

    [Theory]
    [InlineData(EngagementModifierPersistence.Matchup, true)]
    [InlineData(EngagementModifierPersistence.Engagement, false)]
    public void AssessEngagement_ModifierPersistence_ReactivatesInNextMatchupOnlyWhenPersistenceEnds(EngagementModifierPersistence persistence,
        bool expectedActivatedInSecondMatchup)
    {
        // Arrange
        var modifier = CreateModifier(EngagementModifierScope.Participant, EngagementPhase.Start, persistence);

        var initiator = new EngagementParticipant(1, [CreateDamageSource()], [modifier.Object]);
        var target = new EngagementParticipant(2, Array.Empty<IDamageMitigator>());
        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f), new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var report = _system.AssessEngagement(scenario, CreateStandardAssessmentOptions());

        // Assert
        Assert.Equal(2, report.Assessments.Count);
        Assert.Contains(report.Assessments.First().ModifiersAppliedToInitiator, m => m.Modifier == modifier.Object);
        Assert.Equal(expectedActivatedInSecondMatchup, report.Assessments.Last().ModifiersAppliedToInitiator.Any(m => m.Modifier == modifier.Object));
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
    public void PredictEngagement_AllSamplesInvalid_ReturnsNeutralFavorWithFirstValidation()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        SetupTestAnalyzerAssessments(
            CreateInvalidAssessment(initiator, target),
            CreateInvalidAssessment(initiator, target),
            CreateInvalidAssessment(initiator, target));

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, CreateTestAnalyzerPredictionOptions(3));

        // Assert
        var matchupPrediction = Assert.Single(prediction.Predictions);
        Assert.Equal(MatchupStatus.InvalidMatchup, matchupPrediction.Validation.Status);
        Assert.Equal(0f, matchupPrediction.Favor.Score);
        Assert.Equal(EngagementProbability.Neutral, matchupPrediction.Favor.Probability);
        Assert.Equal(0f, prediction.Favor.Score);
        Assert.Equal(EngagementProbability.Neutral, prediction.Favor.Probability);
    }

    [Fact]
    public void PredictEngagement_SomeSamplesInvalid_AveragesOnlyValidSamples()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        // Effective (+1) by the initiator and Normal (0) by the target scores 1 / (2 strikes * 2) = 0.25
        var validAssessment = CreateAssessment(initiator, target,
            CreateStrike(initiator, target, StrikeClassification.Effective, 20f),
            CreateStrike(target, initiator, StrikeClassification.Normal, 5f));
        SetupTestAnalyzerAssessments(validAssessment, CreateInvalidAssessment(initiator, target), validAssessment);

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, CreateTestAnalyzerPredictionOptions(3));

        // Assert
        var matchupPrediction = Assert.Single(prediction.Predictions);
        Assert.True(matchupPrediction.Validation.IsValid);
        Assert.Equal(0.25f, matchupPrediction.Favor.Score);
        Assert.Equal(EngagementProbability.LeansInitiator, matchupPrediction.Favor.Probability);
        Assert.Equal(0.25f, prediction.Favor.Score);
    }

    [Fact]
    public void PredictEngagement_NullOptions_RunsSingleSample()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        // TestAnalyzer throws if asked for more assessments than it was given
        SetupTestAnalyzerAssessments(CreateAssessment(initiator, target));
        SetupSystemDefaultAnalyzer();

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario);

        // Assert
        Assert.Single(prediction.Predictions);
    }

    [Fact]
    public void PredictEngagement_OptionsWithoutSampleAmount_RunsSingleSample()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        // TestAnalyzer throws if asked for more assessments than it was given
        SetupTestAnalyzerAssessments(CreateAssessment(initiator, target));

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);
        var options = new ScenarioPredictionOptions
        {
            MatchupOptions = new ScenarioMatchupOptions().WithAnalyzer<TestAnalyzer>()
        };

        // Act
        var prediction = _system.PredictEngagement(scenario, options);

        // Assert
        Assert.Single(prediction.Predictions);
    }

    [Fact]
    public void PredictEngagement_ZeroSamples_ReturnsNeutralFavorWithoutPredictions()
    {
        // Arrange
        var scenario = new TestScenario([new EngagementMatchup(CreateParticipant(1), CreateParticipant(2), 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, new ScenarioPredictionOptions { SampleAmount = 0 });

        // Assert
        Assert.Empty(prediction.Predictions);
        Assert.Equal(0f, prediction.Favor.Score);
        Assert.Equal(EngagementProbability.Neutral, prediction.Favor.Probability);
    }

    [Theory]
    [InlineData(StrikeClassification.Mitigated, -1f, EngagementProbability.TargetOverMatch)]
    [InlineData(StrikeClassification.Ineffective, -0.5f, EngagementProbability.FavorsTarget)]
    [InlineData(StrikeClassification.Normal, 0f, EngagementProbability.Neutral)]
    [InlineData(StrikeClassification.Effective, 0.5f, EngagementProbability.FavorsInitiator)]
    [InlineData(StrikeClassification.OverMatch, 1f, EngagementProbability.InitiatorOverMatch)]
    public void PredictEngagement_SingleInitiatorStrike_MapsClassificationToFavor(StrikeClassification classification, float expectedScore,
        EngagementProbability expectedProbability)
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        SetupTestAnalyzerAssessments(CreateAssessment(initiator, target, CreateStrike(initiator, target, classification, 10f)));

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, CreateTestAnalyzerPredictionOptions(1));

        // Assert
        var matchupPrediction = Assert.Single(prediction.Predictions);
        Assert.Equal(expectedScore, matchupPrediction.Favor.Score);
        Assert.Equal(expectedProbability, matchupPrediction.Favor.Probability);
    }

    [Fact]
    public void PredictEngagement_TargetStrike_InvertsFavor()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        SetupTestAnalyzerAssessments(CreateAssessment(initiator, target, CreateStrike(target, initiator, StrikeClassification.Effective, 10f)));

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, CreateTestAnalyzerPredictionOptions(1));

        // Assert
        var matchupPrediction = Assert.Single(prediction.Predictions);
        Assert.Equal(-0.5f, matchupPrediction.Favor.Score);
        Assert.Equal(EngagementProbability.FavorsTarget, matchupPrediction.Favor.Probability);
    }

    [Fact]
    public void PredictEngagement_SlightTargetAdvantage_ReturnsLeansTarget()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        SetupTestAnalyzerAssessments(CreateAssessment(initiator, target,
            CreateStrike(initiator, target, StrikeClassification.Normal, 10f),
            CreateStrike(target, initiator, StrikeClassification.Effective, 10f)));

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, CreateTestAnalyzerPredictionOptions(1));

        // Assert
        var matchupPrediction = Assert.Single(prediction.Predictions);
        Assert.Equal(-0.25f, matchupPrediction.Favor.Score);
        Assert.Equal(EngagementProbability.LeansTarget, matchupPrediction.Favor.Probability);
    }

    [Fact]
    public void PredictEngagement_StrikesFromBothSides_EstimatesDamagePerSide()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        SetupTestAnalyzerAssessments(
            CreateAssessment(initiator, target,
                CreateStrike(initiator, target, StrikeClassification.Normal, 20f),
                CreateStrike(target, initiator, StrikeClassification.Normal, 5f)),
            CreateAssessment(initiator, target,
                CreateStrike(initiator, target, StrikeClassification.Normal, 40f),
                CreateStrike(target, initiator, StrikeClassification.Normal, 15f)));

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, CreateTestAnalyzerPredictionOptions(2));

        // Assert
        var matchupPrediction = Assert.Single(prediction.Predictions);
        Assert.Equal(30f, matchupPrediction.EstimatedDamageToTarget);
        Assert.Equal(10f, matchupPrediction.EstimatedDamageToInitiator);
    }

    [Fact]
    public void PredictEngagement_ValidAssessmentWithoutStrikes_ReturnsNeutralFavor()
    {
        // Arrange
        var initiator = CreateParticipant(1);
        var target = CreateParticipant(2);
        SetupTestAnalyzerAssessments(CreateAssessment(initiator, target));

        var scenario = new TestScenario([new EngagementMatchup(initiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, CreateTestAnalyzerPredictionOptions(1));

        // Assert
        var matchupPrediction = Assert.Single(prediction.Predictions);
        Assert.True(matchupPrediction.Validation.IsValid);
        Assert.Equal(0f, matchupPrediction.Favor.Score);
        Assert.Equal(EngagementProbability.Neutral, matchupPrediction.Favor.Probability);
    }

    [Fact]
    public void PredictEngagement_MultipleMatchups_AveragesAggregateFavor()
    {
        // Arrange
        var firstInitiator = CreateParticipant(1);
        var secondInitiator = CreateParticipant(3);
        var target = CreateParticipant(2);
        SetupTestAnalyzerAssessments(
            CreateAssessment(firstInitiator, target, CreateStrike(firstInitiator, target, StrikeClassification.OverMatch, 10f)),
            CreateAssessment(secondInitiator, target, CreateStrike(secondInitiator, target, StrikeClassification.Normal, 10f)));

        var scenario = new TestScenario([new EngagementMatchup(firstInitiator, target, 0f), new EngagementMatchup(secondInitiator, target, 0f)]);

        // Act
        var prediction = _system.PredictEngagement(scenario, CreateTestAnalyzerPredictionOptions(1));

        // Assert
        Assert.Equal(2, prediction.Predictions.Count);
        Assert.Equal(0.5f, prediction.Favor.Score);
        Assert.Equal(EngagementProbability.FavorsInitiator, prediction.Favor.Probability);
    }

    #endregion

    #region Helpers

    private static EngagementParticipant CreateParticipant(int ownerId)
        => new(ownerId, Array.Empty<IDamageSource>());

    private static MatchupAssessment CreateAssessment(IEngagementParticipant initiator, IEngagementParticipant target, params StrikeAssessment[] strikes)
        => new()
        {
            Validation = new MatchupValidation(MatchupStatus.Valid),
            Initiator = initiator,
            Target = target,
            StrikeAssessments = strikes
        };

    private static MatchupAssessment CreateInvalidAssessment(IEngagementParticipant initiator, IEngagementParticipant target)
        => new()
        {
            Validation = new MatchupValidation(MatchupStatus.InvalidMatchup),
            Initiator = initiator,
            Target = target
        };

    private static StrikeAssessment CreateStrike(IEngagementParticipant striker, IEngagementParticipant target, StrikeClassification classification,
        float trueDamage)
        => new()
        {
            Striker = striker,
            Target = target,
            Classification = classification,
            TrueDamage = trueDamage,
            Impact = default!
        };

    private static IDamageSource CreateDamageSource(params IEngagementModifier[] modifiers)
    {
        var source = new Mock<IDamageSource>();
        source.Setup(m => m.GetComposition())
            .Returns(new DamageSourceComposition
            {
                DamageRange = new(10f, 10f),
                StrikeRange = new(0f, 10f),
                CriticalMultiplier = new(1f, 1f),
                Modifiers = modifiers
            });

        return source.Object;
    }

    private static Mock<IEngagementModifier> CreateModifier(EngagementModifierScope scope, EngagementPhase phase, EngagementModifierPersistence persistence)
    {
        var modifier = new Mock<IEngagementModifier>();
        modifier.SetupGet(m => m.Scope).Returns(scope);
        modifier.SetupGet(m => m.Phase).Returns(phase);
        modifier.SetupGet(m => m.Condition).Returns(EngagementModifierRollCondition.Always);
        modifier.SetupGet(m => m.RollFrequency).Returns(ModifierRollFrequency.Matchup);
        modifier.SetupGet(m => m.Persistence).Returns(persistence);
        modifier.Setup(m => m.GetSpecification()).Returns(new EngagementModifierSpecification());

        return modifier;
    }

    private static ScenarioAssessmentOptions CreateStandardAssessmentOptions()
        => new()
        {
            MatchupOptions = new ScenarioMatchupOptions { ProbabilityProvider = ProbabilityProvider.MostLikely }
        };

    private static ScenarioPredictionOptions CreateTestAnalyzerPredictionOptions(long sampleAmount)
        => new()
        {
            SampleAmount = sampleAmount,
            MatchupOptions = new ScenarioMatchupOptions().WithAnalyzer<TestAnalyzer>()
        };

    private void SetupTestAnalyzerAssessments(params MatchupAssessment[] assessments)
        => _mockServiceProvider.Setup(m => m.GetService(It.Is<Type>(t => t == typeof(IList<MatchupAssessment>))))
            .Returns(new List<MatchupAssessment>(assessments));

    private void SetupSystemDefaultAnalyzer()
    {
        var options = new EngagementSystemOptions();
        options.WithDefaultAnalyzer<TestAnalyzer>();
        _mockOptions.SetupGet(m => m.Value).Returns(options);
    }

    #endregion
}
