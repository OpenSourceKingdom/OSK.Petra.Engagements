using Moq;
using OSK.DataStructures;
using OSK.Petra.Engagements.Analyzers.Standard;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements.UnitTests.Analyzers.Standard;

public class StandardMatchupAnalyzerTests
{
    #region Variables

    private readonly Mock<IDamageEvaluator> _mockEvaluator;
    private readonly Mock<IProbabilityRoller> _mockRoller;

    private readonly StandardMatchupAnalyzer _analyzer;

    #endregion

    #region Constructors

    public StandardMatchupAnalyzerTests()
    {
        _mockEvaluator = new Mock<IDamageEvaluator>();
        _mockEvaluator.Setup(m => m.EvaluateEffectiveness(It.IsAny<IDamageSource>(), It.IsAny<IDamageMitigator>()))
            .Returns(1f);

        // Midpoint rolls keep damage deterministic and make Chance(p) succeed only when p >= 0.5
        _mockRoller = new Mock<IProbabilityRoller>();
        _mockRoller.Setup(m => m.Roll(It.IsAny<double>(), It.IsAny<double>()))
            .Returns((double min, double max) => (min + max) / 2);

        _analyzer = new StandardMatchupAnalyzer(_mockEvaluator.Object);
    }

    #endregion

    #region AssessMatchup

    [Fact]
    public void AssessMatchup_NullContext_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _analyzer.AssessMatchup(null!));
    }

    [Fact]
    public void AssessMatchup_InitiatorWithoutDamageSources_ReturnsInvalidMatchupWithoutStrikes()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1));
        var target = CreateSnapshot(CreateParticipant(2));
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(MatchupStatus.InvalidMatchup, assessment.Validation.Status);
        Assert.Empty(assessment.StrikeAssessments);
    }

    [Fact]
    public void AssessMatchup_TargetBeyondStrikeRange_ReturnsOutOfRange()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f, strikeMin: 0, strikeMax: 5)]);
        var target = CreateSnapshot(CreateParticipant(2));
        var context = CreateContext(initiator, target, distance: 20f);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(MatchupStatus.OutOfRange, assessment.Validation.Status);
        Assert.Empty(assessment.StrikeAssessments);
    }

    [Theory]
    [InlineData(FriendlyFireMode.Disallowed, 1, null, 1, null)]
    [InlineData(FriendlyFireMode.Disallowed, 1, 5, 2, 5)]
    [InlineData(FriendlyFireMode.OwnerAllowed, 1, 5, 2, 5)]
    [InlineData(FriendlyFireMode.TeamAllowed, 1, null, 1, null)]
    public void AssessMatchup_FriendlyFireBlockedByMode_ReturnsProhibited(FriendlyFireMode mode, int initiatorOwner, int? initiatorTeam,
        int targetOwner, int? targetTeam)
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(initiatorOwner, initiatorTeam), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(targetOwner, targetTeam));
        var context = CreateContext(initiator, target, options: new ScenarioMatchupOptions { FriendlyFireMode = mode });

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(MatchupStatus.Prohibited, assessment.Validation.Status);
        Assert.Empty(assessment.StrikeAssessments);
    }

    [Theory]
    [InlineData(FriendlyFireMode.Disallowed, 1, null, 2, null)]
    [InlineData(FriendlyFireMode.Disallowed, 1, 5, 2, 6)]
    [InlineData(FriendlyFireMode.OwnerAllowed, 1, null, 1, null)]
    [InlineData(FriendlyFireMode.TeamAllowed, 1, 5, 2, 5)]
    [InlineData(FriendlyFireMode.Unrestricted, 1, null, 1, null)]
    public void AssessMatchup_EngagementAllowedByMode_ReturnsValid(FriendlyFireMode mode, int initiatorOwner, int? initiatorTeam,
        int targetOwner, int? targetTeam)
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(initiatorOwner, initiatorTeam), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(targetOwner, targetTeam));
        var context = CreateContext(initiator, target, options: new ScenarioMatchupOptions { FriendlyFireMode = mode });

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(MatchupStatus.Valid, assessment.Validation.Status);
        Assert.Single(assessment.StrikeAssessments);
    }

    [Fact]
    public void AssessMatchup_UnprotectedTarget_ReturnsOverMatchStrikeWithRolledDamage()
    {
        // Arrange
        var source = CreateSource(40f);
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [source]);
        var target = CreateSnapshot(CreateParticipant(2));
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.True(assessment.Validation.IsValid);
        Assert.Same(initiator.Participant, assessment.Initiator);
        Assert.Same(target.Participant, assessment.Target);

        var strike = Assert.Single(assessment.StrikeAssessments);
        Assert.Same(initiator.Participant, strike.Striker);
        Assert.Same(target.Participant, strike.Target);
        Assert.Same(source.Source, strike.Impact.DamageSource);
        Assert.Equal(40f, strike.Impact.Damage);
        Assert.Equal(1f, strike.Impact.DamageMultiplier);
        Assert.False(strike.Impact.IsCritical);
        Assert.Empty(strike.Mitigations);
        Assert.Equal(StrikeClassification.OverMatch, strike.Classification);
    }

    [Theory]
    [InlineData(150f, StrikeClassification.Mitigated)]
    [InlineData(100f, StrikeClassification.Mitigated)]
    [InlineData(80f, StrikeClassification.Ineffective)]
    [InlineData(50f, StrikeClassification.Normal)]
    [InlineData(10f, StrikeClassification.Effective)]
    [InlineData(0f, StrikeClassification.OverMatch)]
    public void AssessMatchup_MitigatorProtection_ClassifiesStrikeByPenetration(float protection, StrikeClassification expected)
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(100f)]);
        var target = CreateSnapshot(CreateParticipant(2), mitigators: [CreateMitigator(protection)]);
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        Assert.Equal(expected, strike.Classification);
    }

    [Fact]
    public void AssessMatchup_ZeroBaseDamage_ClassifiesStrikeAsMitigated()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(0f)]);
        var target = CreateSnapshot(CreateParticipant(2));
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        Assert.Equal(StrikeClassification.Mitigated, strike.Classification);
    }

    [Fact]
    public void AssessMatchup_ReducedEffectiveness_RecordsMitigationDetails()
    {
        // Arrange
        var source = CreateSource(100f);
        var mitigator = CreateMitigator(30f);
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [source]);
        var target = CreateSnapshot(CreateParticipant(2), mitigators: [mitigator]);
        var context = CreateContext(initiator, target);

        _mockEvaluator.Setup(m => m.EvaluateEffectiveness(source.Source, mitigator.Mitigator))
            .Returns(0.5f);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        var mitigation = Assert.Single(strike.Mitigations);
        Assert.Same(mitigator.Mitigator, mitigation.Mitigator);
        Assert.Equal(30f, mitigation.Protection);
        Assert.Equal(30f, mitigation.AppliedProtection);
        Assert.Equal(0.5f, mitigation.StrikeEffectiveness);
        // 100 damage at 0.5 effectiveness = 50, minus 30 protection = 20 of 100 penetrates
        Assert.Equal(StrikeClassification.Ineffective, strike.Classification);
        _mockEvaluator.Verify(m => m.EvaluateEffectiveness(source.Source, mitigator.Mitigator), Times.Once);
    }

    [Fact]
    public void AssessMatchup_ProtectionExceedsDamage_CapsAppliedProtectionAtDamage()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(20f)]);
        var target = CreateSnapshot(CreateParticipant(2), mitigators: [CreateMitigator(50f)]);
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var mitigation = Assert.Single(Assert.Single(assessment.StrikeAssessments).Mitigations);
        Assert.Equal(50f, mitigation.Protection);
        Assert.Equal(20f, mitigation.AppliedProtection);
    }

    [Fact]
    public void AssessMatchup_MultipleMitigators_AppliesEachToRemainingDamage()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(100f)]);
        var target = CreateSnapshot(CreateParticipant(2), mitigators: [CreateMitigator(30f), CreateMitigator(50f)]);
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        Assert.Equal(2, strike.Mitigations.Count);
        Assert.Equal(30f, strike.Mitigations.First().AppliedProtection);
        Assert.Equal(50f, strike.Mitigations.Last().AppliedProtection);
        // 100 - 30 - 50 = 20 of 100 penetrates
        Assert.Equal(StrikeClassification.Ineffective, strike.Classification);
    }

    [Fact]
    public void AssessMatchup_CriticalStrike_AppliesCriticalMultiplier()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(40f, criticalChance: 1f, criticalMultiplier: 3f)]);
        var target = CreateSnapshot(CreateParticipant(2));
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        Assert.Equal(40f, strike.Impact.Damage);
        Assert.Equal(3f, strike.Impact.DamageMultiplier);
        Assert.True(strike.Impact.IsCritical);
    }

    [Fact]
    public void AssessMatchup_DamagePartiallyMitigated_ReportsPostMitigationTrueDamage()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(100f)]);
        var target = CreateSnapshot(CreateParticipant(2), mitigators: [CreateMitigator(30f)]);
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        Assert.Equal(70f, strike.TrueDamage);
    }

    [Fact]
    public void AssessMatchup_MultipleDamageSources_StrikesOncePerSource()
    {
        // Arrange
        var firstSource = CreateSource(10f);
        var secondSource = CreateSource(20f);
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [firstSource, secondSource]);
        var target = CreateSnapshot(CreateParticipant(2));
        var context = CreateContext(initiator, target);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(2, assessment.StrikeAssessments.Count);
        Assert.Same(firstSource.Source, assessment.StrikeAssessments.First().Impact.DamageSource);
        Assert.Same(secondSource.Source, assessment.StrikeAssessments.Last().Impact.DamageSource);
        context.Verify(m => m.BeginStrike(), Times.Exactly(2));
    }

    [Fact]
    public void AssessMatchup_DamageSourceOutOfRange_StrikesOnlyWithSourcesInRange()
    {
        // Arrange
        var shortSource = CreateSource(10f, strikeMin: 0f, strikeMax: 2f);
        var longSource = CreateSource(20f, strikeMin: 0f, strikeMax: 10f);
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [shortSource, longSource]);
        var target = CreateSnapshot(CreateParticipant(2));
        var context = CreateContext(initiator, target, distance: 5f);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        Assert.Same(longSource.Source, strike.Impact.DamageSource);
        context.Verify(m => m.BeginStrike(), Times.Once);
    }

    [Fact]
    public void AssessMatchup_CounterStrikerSourceOutOfRange_CounterStrikesOnlyWithSourcesInRange()
    {
        // Arrange
        var shortSource = CreateSource(10f, strikeMin: 0f, strikeMax: 2f);
        var longSource = CreateSource(20f, strikeMin: 0f, strikeMax: 10f);
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2), counterStrikeChance: 1f, sources: [shortSource, longSource]);
        var context = CreateContext(initiator, target, distance: 5f, options: CreateCounterOptions(CounterStrikeMode.TargetOnly, 5));

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(2, assessment.StrikeAssessments.Count);
        Assert.Same(longSource.Source, assessment.StrikeAssessments.Last().Impact.DamageSource);
    }

    [Theory]
    [InlineData(CounterStrikeMode.None, 5)]
    [InlineData(CounterStrikeMode.Chained, 0)]
    public void AssessMatchup_CounterStrikeDisabled_OnlyInitiatorStrikes(CounterStrikeMode mode, int maxDepth)
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2), counterStrikeChance: 1f, sources: [CreateSource(10f)]);
        var context = CreateContext(initiator, target, options: CreateCounterOptions(mode, maxDepth));

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        Assert.Same(initiator.Participant, strike.Striker);
    }

    [Fact]
    public void AssessMatchup_CounterStrikeTargetOnly_TargetStrikesBackOnce()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), counterStrikeChance: 1f, sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2), counterStrikeChance: 1f, sources: [CreateSource(10f)]);
        var context = CreateContext(initiator, target, options: CreateCounterOptions(CounterStrikeMode.TargetOnly, 5));

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(2, assessment.StrikeAssessments.Count);
        var counter = assessment.StrikeAssessments.Last();
        Assert.Same(target.Participant, counter.Striker);
        Assert.Same(initiator.Participant, counter.Target);
    }

    [Fact]
    public void AssessMatchup_CounterStrikeChained_AlternatesStrikersUntilMaxDepth()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), counterStrikeChance: 1f, sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2), counterStrikeChance: 1f, sources: [CreateSource(10f)]);
        var context = CreateContext(initiator, target, options: CreateCounterOptions(CounterStrikeMode.Chained, 1));

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strikers = assessment.StrikeAssessments.Select(s => s.Striker).ToArray();
        Assert.Equal([initiator.Participant, target.Participant, initiator.Participant], strikers);
    }

    [Theory]
    [InlineData(0f, 1)]
    [InlineData(0.4f, 1)]
    [InlineData(0.6f, 2)]
    [InlineData(1f, 2)]
    public void AssessMatchup_TargetCounterStrikeChance_CounterStrikesWhenChanceSucceeds(float counterStrikeChance, int expectedStrikes)
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2), counterStrikeChance: counterStrikeChance, sources: [CreateSource(10f)]);
        var context = CreateContext(initiator, target, options: CreateCounterOptions(CounterStrikeMode.TargetOnly, 5));

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(expectedStrikes, assessment.StrikeAssessments.Count);
    }

    [Fact]
    public void AssessMatchup_TargetSourcesOutOfRange_DoesNotCounterStrike()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f, strikeMin: 0f, strikeMax: 10f)]);
        var target = CreateSnapshot(CreateParticipant(2), counterStrikeChance: 1f, sources: [CreateSource(10f, strikeMin: 0f, strikeMax: 2f)]);
        var context = CreateContext(initiator, target, distance: 5f, options: CreateCounterOptions(CounterStrikeMode.TargetOnly, 5));

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Single(assessment.StrikeAssessments);
    }

    [Fact]
    public void AssessMatchup_TargetWithoutDamageSources_DoesNotCounterStrike()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2), counterStrikeChance: 1f);
        var context = CreateContext(initiator, target, options: CreateCounterOptions(CounterStrikeMode.TargetOnly, 5));

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Single(assessment.StrikeAssessments);
    }

    [Fact]
    public void AssessMatchup_RepeatedOnSameAnalyzer_CounterStrikesEachTime()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2), counterStrikeChance: 1f, sources: [CreateSource(10f)]);
        var context = CreateContext(initiator, target, options: CreateCounterOptions(CounterStrikeMode.TargetOnly, 5));

        _analyzer.AssessMatchup(context.Object);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Equal(2, assessment.StrikeAssessments.Count);
    }

    [Fact]
    public void AssessMatchup_InitiatorModifierActivated_ReportsModifierAppliedToInitiator()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2));
        var roller = CreateModifierRoller(EngagementPhase.Start, null, initiator.Participant);
        var details = CreateDetails(participantModifiers: new()
        {
            { initiator.Participant, new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> { { initiator.Composition, [roller.Object] } } }
        });
        var context = CreateContext(initiator, target, details: details);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var applied = Assert.Single(assessment.ModifiersAppliedToInitiator);
        Assert.Same(roller.Object.Modifier, applied.Modifier);
        Assert.Same(initiator.Participant, applied.Holder);
        Assert.Equal(1, applied.UsageAttempts);
        Assert.Equal(1, applied.AppliedCount);
    }

    [Fact]
    public void AssessMatchup_ModifierCannotRoll_DoesNotRollModifier()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2));
        var roller = CreateModifierRoller(EngagementPhase.Start, null, initiator.Participant);
        roller.SetupGet(m => m.CanRoll).Returns(false);
        var details = CreateDetails(participantModifiers: new()
        {
            { initiator.Participant, new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> { { initiator.Composition, [roller.Object] } } }
        });
        var context = CreateContext(initiator, target, details: details);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        Assert.Empty(assessment.ModifiersAppliedToInitiator);
        roller.Verify(m => m.Roll(It.IsAny<EngagementPhase>(), It.IsAny<EngagementModifierRollCondition?>()), Times.Never);
    }

    [Fact]
    public void AssessMatchup_MatchupModifierActivated_ModifiesContext()
    {
        // Arrange
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(10f)]);
        var target = CreateSnapshot(CreateParticipant(2));
        var matchupModifier = new Mock<IEngagementMatchupModifier>();
        var roller = CreateModifierRoller(EngagementPhase.Start, null, null, matchupModifier.Object);
        var context = CreateContext(initiator, target, details: CreateDetails(scenarioModifiers: [roller.Object]));

        // Act
        _analyzer.AssessMatchup(context.Object);

        // Assert
        matchupModifier.Verify(m => m.Modify(context.Object), Times.Once);
    }

    [Fact]
    public void AssessMatchup_DamageSourceModifierActivatedOnStrike_ReportsModifierOnImpact()
    {
        // Arrange
        var source = CreateSource(10f);
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [source]);
        var target = CreateSnapshot(CreateParticipant(2));
        var roller = CreateModifierRoller(EngagementPhase.Strike, EngagementModifierRollCondition.OnStrike, initiator.Participant);
        var details = CreateDetails(participantModifiers: new()
        {
            { initiator.Participant, new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> { { source.Composition, [roller.Object] } } }
        });
        var context = CreateContext(initiator, target, details: details);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var strike = Assert.Single(assessment.StrikeAssessments);
        var applied = Assert.Single(strike.Impact.AppliedModifiers);
        Assert.Same(roller.Object.Modifier, applied.Modifier);
    }

    [Fact]
    public void AssessMatchup_MitigatorModifierActivatedOnDamageMitigated_ReportsModifierOnMitigation()
    {
        // Arrange
        var mitigator = CreateMitigator(30f);
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [CreateSource(100f)]);
        var target = CreateSnapshot(CreateParticipant(2), mitigators: [mitigator]);
        var roller = CreateModifierRoller(EngagementPhase.Strike, EngagementModifierRollCondition.OnDamageMitigated, target.Participant);
        var details = CreateDetails(participantModifiers: new()
        {
            { target.Participant, new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> { { mitigator.Composition, [roller.Object] } } }
        });
        var context = CreateContext(initiator, target, details: details);

        // Act
        var assessment = _analyzer.AssessMatchup(context.Object);

        // Assert
        var mitigation = Assert.Single(Assert.Single(assessment.StrikeAssessments).Mitigations);
        var applied = Assert.Single(mitigation.AppliedModifiers);
        Assert.Same(roller.Object.Modifier, applied.Modifier);
    }

    [Theory]
    [InlineData(0f, 0f, EngagementModifierRollCondition.OnDamageMitigated, 0)]
    [InlineData(30f, 0f, EngagementModifierRollCondition.OnDamageMitigated, 1)]
    [InlineData(0f, 1f, EngagementModifierRollCondition.OnDamageMitigated, 0)]
    [InlineData(100f, 0f, EngagementModifierRollCondition.OnDamageIncurred, 0)]
    [InlineData(30f, 0f, EngagementModifierRollCondition.OnDamageIncurred, 1)]
    [InlineData(0f, 0f, EngagementModifierRollCondition.OnCritical, 0)]
    [InlineData(0f, 1f, EngagementModifierRollCondition.OnCritical, 1)]
    public void AssessMatchup_StrikeOutcome_RollsConditionalModifiersOnlyWhenConditionOccurs(float protection, float criticalChance,
        EngagementModifierRollCondition condition, int expectedRolls)
    {
        // Arrange
        var source = CreateSource(100f, criticalChance: criticalChance, criticalMultiplier: 2f);
        var initiator = CreateSnapshot(CreateParticipant(1), sources: [source]);
        var target = CreateSnapshot(CreateParticipant(2), mitigators: [CreateMitigator(protection)]);
        var roller = CreateModifierRoller(EngagementPhase.Strike, condition, initiator.Participant);
        var details = CreateDetails(participantModifiers: new()
        {
            { initiator.Participant, new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> { { source.Composition, [roller.Object] } } }
        });
        var context = CreateContext(initiator, target, details: details);

        // Act
        _analyzer.AssessMatchup(context.Object);

        // Assert
        roller.Verify(m => m.Roll(EngagementPhase.Strike, condition), Times.Exactly(expectedRolls));
    }

    #endregion

    #region Helpers

    private static IEngagementParticipant CreateParticipant(int ownerId, int? teamId = null)
    {
        var participant = new Mock<IEngagementParticipant>();
        participant.SetupGet(m => m.OwnerId).Returns(ownerId);
        participant.SetupGet(m => m.TeamId).Returns(teamId);

        return participant.Object;
    }

    private static DamageSourceSnapshot CreateSource(float damage, float strikeMin = 0f, float strikeMax = 100f,
        float criticalChance = 0f, float criticalMultiplier = 1f)
    {
        var composition = new DamageSourceComposition
        {
            DamageRange = new MinMax<float>(damage, damage),
            StrikeRange = new MinMax<float>(strikeMin, strikeMax),
            CriticalChance = criticalChance,
            CriticalMultiplier = new MinMax<float>(criticalMultiplier, criticalMultiplier)
        };

        return new DamageSourceSnapshot(new Mock<IDamageSource>().Object, composition, []);
    }

    private static DamageMitigatorSnapshot CreateMitigator(float protection)
    {
        var composition = new MitigatorComposition
        {
            ProtectionRange = new MinMax<float>(protection, protection)
        };

        return new DamageMitigatorSnapshot(new Mock<IDamageMitigator>().Object, composition, []);
    }

    private static EngagementParticipantSnapshot CreateSnapshot(IEngagementParticipant participant, float counterStrikeChance = 0f,
        DamageSourceSnapshot[]? sources = null, DamageMitigatorSnapshot[]? mitigators = null)
        => new(participant, new EngagementParticipantComposition { CounterStrikeChance = counterStrikeChance },
            sources ?? [], mitigators ?? [], []);

    private static ScenarioMatchupOptions CreateCounterOptions(CounterStrikeMode mode, int maxDepth)
        => new()
        {
            FriendlyFireMode = FriendlyFireMode.Unrestricted,
            CounterStrikeOptions = new CounterStrikeOptions { Mode = mode, MaxCounterStrikeDepth = maxDepth }
        };

    private static MatchupModifierDetails CreateDetails(IReadOnlyCollection<IModifierRoller>? scenarioModifiers = null,
        Dictionary<IEngagementParticipant, IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>>? participantModifiers = null)
        => new(scenarioModifiers ?? [], [], participantModifiers ?? []);

    private static Mock<IModifierRoller> CreateModifierRoller(EngagementPhase phase, EngagementModifierRollCondition? condition,
        IEngagementParticipant? holder, IEngagementModifier? modifier = null)
    {
        var roller = new Mock<IModifierRoller>();
        roller.SetupGet(m => m.Modifier).Returns(modifier ?? new Mock<IEngagementModifier>().Object);
        roller.SetupGet(m => m.Holder).Returns(holder);
        roller.SetupGet(m => m.CanRoll).Returns(true);
        roller.SetupGet(m => m.RollAttempts).Returns(1);
        roller.SetupGet(m => m.RollsSucceeded).Returns(1);
        roller.Setup(m => m.Roll(phase, condition)).Returns(ModifierRollResult.Activated);

        return roller;
    }

    private Mock<IEngagementMatchupContext> CreateContext(EngagementParticipantSnapshot initiator, EngagementParticipantSnapshot target,
        float distance = 0f, ScenarioMatchupOptions? options = null, MatchupModifierDetails? details = null)
    {
        var context = new Mock<IEngagementMatchupContext>();
        context.SetupGet(m => m.Initiator).Returns(initiator);
        context.SetupGet(m => m.Target).Returns(target);
        context.SetupGet(m => m.StrikeDistance).Returns(distance);
        context.SetupGet(m => m.Options).Returns(options ?? new ScenarioMatchupOptions { FriendlyFireMode = FriendlyFireMode.Unrestricted });
        context.SetupGet(m => m.ProbabilityRoller).Returns(_mockRoller.Object);
        context.SetupGet(m => m.ModifierDetails).Returns(details ?? CreateDetails());

        return context;
    }

    #endregion
}
