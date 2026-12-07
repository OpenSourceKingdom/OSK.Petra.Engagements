using Moq;
using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements.UnitTests.Internal.Services;

public class ModifierRollerTests
{
    #region Variables

    private readonly Mock<IEngagementModifier> _mockModifier = new();
    private readonly Mock<IProbabilityRoller> _mockRoller = new();
    private readonly Mock<IEngagementParticipant> _mockParticipant = new();

    private readonly EngagementModifierSpecification _specification;

    private readonly ModifierRoller _roller;

    #endregion

    #region Constructors

    public ModifierRollerTests()
    {
        _specification = new();
        _mockModifier.Setup(m => m.GetSpecification())
            .Returns(_specification);

        var composition = new EngagementParticipantComposition();
        _roller = new ModifierRoller(_mockModifier.Object, _mockParticipant.Object, composition, ProbabilityProvider.FromRoller(_mockRoller.Object));
    }

    #endregion

    #region ModifierRoller

    [Fact]
    public void ModifierRoller_NullModifierWithoutHolder_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(null!, ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void ModifierRoller_NullProbabilityProviderWithoutHolder_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(_mockModifier.Object, null!));
    }

    [Fact]
    public void ModifierRoller_NullSpecification_ThrowsArgumentNullException()
    {
        // Arrange
        var modifier = new Mock<IEngagementModifier>();
        modifier.Setup(m => m.GetSpecification()).Returns((EngagementModifierSpecification)null!);

        // Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(modifier.Object, ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void ModifierRoller_NullModifierWithHolder_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(null!, _mockParticipant.Object, new EngagementParticipantComposition(), ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void ModifierRoller_NullHolder_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(_mockModifier.Object, null!, new EngagementParticipantComposition(), ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void ModifierRoller_NullEntity_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(_mockModifier.Object, _mockParticipant.Object, null!, ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void ModifierRoller_NullProbabilityProviderWithHolder_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(_mockModifier.Object, _mockParticipant.Object, new EngagementParticipantComposition(), null!));
    }

    #endregion

    #region EffectiveChance

    [Fact]
    public void EffectiveChance_NoChanceSpecified_ReturnsOne()
    {
        // Arrange
        _specification.Chance = null;

        // Act
        var result = _roller.EffectiveChance;

        // Assert
        Assert.Equal(1.0f, result);
    }

    [Fact]
    public void EffectiveChance_ChanceWithoutAdjustment_ReturnsChance()
    {
        // Arrange
        _specification.Chance = 0.75f;

        // Act
        var result = _roller.EffectiveChance;

        // Assert
        Assert.Equal(0.75f, result);
    }

    [Theory]
    [InlineData(0.2f, 0.7f)]
    [InlineData(-0.1f, 0.4f)]
    [InlineData(0.5f, 1.0f)]
    [InlineData(-0.6f, 0.0f)]
    public void EffectiveChance_ChanceAdjusted_ReturnsAdjustedChanceClampedToRange(float adjustment, float expected)
    {
        // Arrange
        _specification.Chance = 0.5f;
        _roller.TryAdjustChance(adjustment);

        // Act
        var result = _roller.EffectiveChance;

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region CanRoll

    [Fact]
    public void CanRoll_NoCaps_ReturnsTrue()
    {
        // Arrange
        _specification.MaxActivations = null;
        _specification.MaxUsageCount = null;

        // Act
        var result = _roller.CanRoll;

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void CanRoll_BelowUsageCap_ReturnsTrue()
    {
        // Arrange
        _specification.MaxActivations = null;
        _specification.MaxUsageCount = 3;

        // Act
        var result = _roller.CanRoll;

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void CanRoll_UsageCapReached_ReturnsFalse()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.MaxActivations = null;
        _specification.MaxUsageCount = 2;

        _roller.Roll(EngagementPhase.Start, null);
        _roller.BeginStrike();
        _roller.Roll(EngagementPhase.Start, null);

        // Act
        var result = _roller.CanRoll;

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanRoll_ActivationCapReached_ReturnsFalse()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.MaxActivations = 2;
        _specification.MaxUsageCount = 3;

        _roller.Roll(EngagementPhase.Start, null);
        _roller.BeginStrike();
        _roller.Roll(EngagementPhase.Start, null);

        // Act
        var result = _roller.CanRoll;

        // Assert
        Assert.False(result);
    }

    #endregion

    #region TryAdjustChance

    [Fact]
    public void TryAdjustChance_BeforeRoll_AddsAdjustment()
    {
        // Arrange
        _specification.Chance = 0.5f;

        // Act
        var result = _roller.TryAdjustChance(0.1f);

        // Assert
        Assert.True(result);
        Assert.Equal(0.1f, _roller.ChanceAdjustment);
        Assert.Equal(0.6f, _roller.EffectiveChance);
    }

    [Fact]
    public void TryAdjustChance_AlreadyRolledInWindow_ReturnsFalse()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = 0.5f;
        _mockRoller.Setup(r => r.Roll(0d, 1d)).Returns(0.1d);

        _roller.Roll(EngagementPhase.Start, null);

        // Act
        var result = _roller.TryAdjustChance(0.1f);

        // Assert
        Assert.False(result);
        Assert.Equal(0f, _roller.ChanceAdjustment);
    }

    [Fact]
    public void TryAdjustChance_NoChanceSpecified_ReturnsFalse()
    {
        // Arrange
        _specification.Chance = null;

        // Act
        var result = _roller.TryAdjustChance(0.1f);

        // Assert
        Assert.False(result);
        Assert.Equal(0f, _roller.ChanceAdjustment);
    }

    [Fact]
    public void TryAdjustChance_ActivationPersisting_ReturnsFalse()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, EngagementModifierPersistence.Matchup);
        _specification.Chance = 1f;

        _roller.Roll(EngagementPhase.Start, null);
        _roller.BeginStrike(); // clears the strike window, persistence remains

        // Act
        var result = _roller.TryAdjustChance(0.1f);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void TryAdjustChance_UsageExhausted_ReturnsFalse()
    {
        // Arrange
        _specification.Chance = 0.5f;
        _specification.MaxUsageCount = 0;

        // Act
        var result = _roller.TryAdjustChance(0.1f);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region BeginStrike

    [Theory]
    [InlineData(ModifierRollFrequency.Strike, 0f)]
    [InlineData(ModifierRollFrequency.Matchup, 0.2f)]
    [InlineData(ModifierRollFrequency.Engagement, 0.2f)]
    public void BeginStrike_RollFrequency_ClearsAdjustmentOnlyForStrikeFrequency(ModifierRollFrequency frequency, float expectedAdjustment)
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, frequency, EngagementModifierPersistence.None);
        _specification.Chance = 0.5f;
        _roller.TryAdjustChance(0.2f);

        // Act
        _roller.BeginStrike();

        // Assert
        Assert.Equal(expectedAdjustment, _roller.ChanceAdjustment);
    }

    #endregion

    #region ResetMatchupRoll

    [Theory]
    [InlineData(ModifierRollFrequency.Strike, 0f)]
    [InlineData(ModifierRollFrequency.Matchup, 0f)]
    [InlineData(ModifierRollFrequency.Engagement, 0.2f)]
    public void ResetMatchupRoll_RollFrequency_ClearsAdjustmentUnlessEngagementFrequency(ModifierRollFrequency frequency, float expectedAdjustment)
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, frequency, EngagementModifierPersistence.None);
        _specification.Chance = 0.5f;
        _roller.TryAdjustChance(0.2f);

        // Act
        _roller.ResetMatchupRoll();

        // Assert
        Assert.Equal(expectedAdjustment, _roller.ChanceAdjustment);
    }

    [Theory]
    [InlineData(EngagementModifierPersistence.Matchup, ModifierRollResult.Activated)]
    [InlineData(EngagementModifierPersistence.Engagement, ModifierRollResult.Active)]
    public void ResetMatchupRoll_ActivationPersisting_EndsPersistenceUnlessEngagementPersistence(EngagementModifierPersistence persistence, 
        ModifierRollResult expectedNextRoll)
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Matchup, persistence);
        _specification.Chance = null;
        _roller.Roll(EngagementPhase.Start, null);

        _roller.ResetMatchupRoll();

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(expectedNextRoll, result);
    }

    #endregion

    #region Roll

    [Fact]
    public void Roll_WrongPhase_ReturnsInvalidRoll()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = 0.5f;

        // Act
        var result = _roller.Roll(EngagementPhase.PreStrike, null);

        // Assert
        Assert.Equal(ModifierRollResult.InvalidRoll, result);
        Assert.Equal(0, _roller.RollAttempts);
    }

    [Fact]
    public void Roll_ConditionNotMet_ReturnsInvalidRoll()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.OnStrike);

        _specification.Chance = 0.5f;

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, EngagementModifierRollCondition.OnDamageMitigated);

        // Assert
        Assert.Equal(ModifierRollResult.InvalidRoll, result);
        Assert.Equal(0, _roller.RollAttempts);
    }

    [Fact]
    public void Roll_NullConditionOutsideStrikePhase_ReturnsInvalidRoll()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Start);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.OnStrike);

        _specification.Chance = null;

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(ModifierRollResult.InvalidRoll, result);
        Assert.Equal(0, _roller.RollAttempts);
    }

    [Fact]
    public void Roll_NullConditionInStrikePhase_TreatsConditionAsOnStrike()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.OnStrike);

        _specification.Chance = null;

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(EngagementModifierRollCondition.Always)]
    [InlineData(EngagementModifierRollCondition.OnStrike)]
    [InlineData(EngagementModifierRollCondition.OnDamageMitigated)]
    [InlineData(EngagementModifierRollCondition.OnDamageIncurred)]
    [InlineData(EngagementModifierRollCondition.OnCritical)]
    public void Roll_AlwaysCondition_ReturnsActivatedForAnyRequestedCondition(EngagementModifierRollCondition? condition)
    {
        // Arrange
        SetupModifier(EngagementPhase.Strike, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = null;

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, condition);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result);
    }

    [Fact]
    public void Roll_NoChanceSpecified_ReturnsActivatedAndCountsSuccess()
    {
        // Arrange
        SetupModifier(EngagementPhase.Strike, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = null;

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result);
        Assert.Equal(1, _roller.RollAttempts);
        Assert.Equal(1, _roller.RollsSucceeded);
        _mockRoller.Verify(r => r.Roll(It.IsAny<double>(), It.IsAny<double>()), Times.Never);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(0.5f, -0.6f)]
    public void Roll_ZeroEffectiveChance_ReturnsFailedAndCountsAttempt(float chance, float adjustment)
    {
        // Arrange
        SetupModifier(EngagementPhase.Strike, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = chance;
        _roller.TryAdjustChance(adjustment);

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(ModifierRollResult.Failed, result);
        Assert.Equal(1, _roller.RollAttempts);
        Assert.Equal(0, _roller.RollsSucceeded);
        _mockRoller.Verify(r => r.Roll(It.IsAny<double>(), It.IsAny<double>()), Times.Never);
    }

    [Theory]
    [InlineData(0.3, ModifierRollResult.Activated)]
    [InlineData(0.5, ModifierRollResult.Activated)]
    [InlineData(0.7, ModifierRollResult.Failed)]
    public void Roll_PartialChance_UsesProbabilityRoll(double rolledValue, ModifierRollResult expected)
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = 0.5f;

        _mockRoller.Setup(r => r.Roll(0d, 1d))
            .Returns(rolledValue);

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(expected, result);
        Assert.Equal(1, _roller.RollAttempts);
        _mockRoller.Verify(r => r.Roll(0d, 1d), Times.Once);
    }

    [Fact]
    public void Roll_ActivationPersisting_ReturnsActiveWithoutNewAttempt()
    {
        // Arrange
        SetupModifier(EngagementPhase.Strike, ModifierRollFrequency.Strike, EngagementModifierPersistence.Matchup);
        _specification.Chance = null;

        _roller.Roll(EngagementPhase.Strike, null);
        _roller.BeginStrike(); // clears the strike window so only persistence can keep it active

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(ModifierRollResult.Active, result);
        Assert.Equal(1, _roller.RollAttempts);
        Assert.Equal(1, _roller.RollsSucceeded);
    }

    [Fact]
    public void Roll_SecondCallInSameWindowWithoutPersistence_ReturnsCachedResultWithoutNewAttempt()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Matchup, EngagementModifierPersistence.None);
        _specification.Chance = null;

        _roller.Roll(EngagementPhase.Start, null);

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(ModifierRollResult.Active, result);
        Assert.Equal(1, _roller.RollAttempts);
    }

    [Fact]
    public void Roll_SecondCallAfterFailureInSameWindow_ReturnsCachedFailureWithoutNewAttempt()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Matchup, EngagementModifierPersistence.Matchup);
        _specification.Chance = 0f;

        _roller.Roll(EngagementPhase.Start, null);

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(ModifierRollResult.Failed, result);
        Assert.Equal(1, _roller.RollAttempts);
        Assert.Equal(0, _roller.RollsSucceeded);
    }

    [Fact]
    public void Roll_NewStrikeWindowForStrikeFrequency_RollsAgain()
    {
        // Arrange
        SetupModifier(EngagementPhase.Strike, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = null;

        _roller.Roll(EngagementPhase.Strike, null);
        _roller.BeginStrike();

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result);
        Assert.Equal(2, _roller.RollAttempts);
        Assert.Equal(2, _roller.RollsSucceeded);
    }

    [Fact]
    public void Roll_FailedRollWithPersistenceInNewWindow_RollsAgain()
    {
        // Arrange
        SetupModifier(EngagementPhase.Strike, ModifierRollFrequency.Strike, EngagementModifierPersistence.Matchup);
        _specification.Chance = 0.5f;

        _mockRoller.SetupSequence(r => r.Roll(0d, 1d))
            .Returns(0.7d)
            .Returns(0.3d);

        _roller.Roll(EngagementPhase.Strike, null);
        _roller.BeginStrike();

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result);
        Assert.Equal(2, _roller.RollAttempts);
        Assert.Equal(1, _roller.RollsSucceeded);
    }

    [Theory]
    [InlineData(EngagementModifierPersistence.None)]
    [InlineData(EngagementModifierPersistence.Matchup)]
    [InlineData(EngagementModifierPersistence.Engagement)]
    public void Roll_UsageCapReachedAfterFailedRoll_ReturnsFailedWithoutAttempt(EngagementModifierPersistence persistence)
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, persistence);
        _specification.Chance = 0f;
        _specification.MaxUsageCount = 1;

        _roller.Roll(EngagementPhase.Start, null);
        _roller.BeginStrike();

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(ModifierRollResult.Failed, result);
        Assert.Equal(1, _roller.RollAttempts);
        Assert.Equal(0, _roller.RollsSucceeded);
    }

    [Fact]
    public void Roll_UsageCapReached_ReturnsExhaustedWithoutAttempt()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = null;
        _specification.MaxUsageCount = 1;

        _roller.Roll(EngagementPhase.Start, null);
        _roller.BeginStrike();

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(ModifierRollResult.Exhausted, result);
        Assert.Equal(1, _roller.RollAttempts);
    }

    [Fact]
    public void Roll_ActivationCapReached_ReturnsExhaustedWithoutAttempt()
    {
        // Arrange
        SetupModifier(EngagementPhase.Start, ModifierRollFrequency.Strike, EngagementModifierPersistence.None);
        _specification.Chance = null;
        _specification.MaxActivations = 1;

        _roller.Roll(EngagementPhase.Start, null);
        _roller.BeginStrike();

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(ModifierRollResult.Exhausted, result);
        Assert.Equal(1, _roller.RollAttempts);
        Assert.Equal(1, _roller.RollsSucceeded);
    }

    #endregion

    #region Helpers

    private void SetupModifier(EngagementPhase phase, ModifierRollFrequency frequency, EngagementModifierPersistence persistence)
    {
        _mockModifier.SetupGet(m => m.Phase).Returns(phase);
        _mockModifier.SetupGet(m => m.Condition).Returns(EngagementModifierRollCondition.Always);
        _mockModifier.SetupGet(m => m.RollFrequency).Returns(frequency);
        _mockModifier.SetupGet(m => m.Persistence).Returns(persistence);
    }

    #endregion
}
