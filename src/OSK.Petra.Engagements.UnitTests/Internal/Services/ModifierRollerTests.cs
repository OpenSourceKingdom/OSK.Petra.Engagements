using Castle.Components.DictionaryAdapter;
using Moq;
using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Probabilities;
using OSK.Petra.Probabilities.Models;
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

    #region Constructor Tests

    [Fact]
    public void Constructor_2Params_WithNullModifier_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(null!, ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void Constructor_2Params_WithNullProbabilityProvider_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(_mockModifier.Object, null!));
    }

    [Fact]
    public void Constructor_4Params_WithNullModifier_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(null!, _mockParticipant.Object, new EngagementParticipantComposition(), ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void Constructor_4Params_WithNullParticipant_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(_mockModifier.Object, null!, new EngagementParticipantComposition(), ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void Constructor_4Params_WithNullComposition_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(_mockModifier.Object, _mockParticipant.Object, null!, ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void Constructor_4Params_WithNullProbabilityProvider_ThrowsArgumentNullException ()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new ModifierRoller(_mockModifier.Object, _mockParticipant.Object, new EngagementParticipantComposition(), null!));
    }

    #endregion

    #region EffectiveChance

    [Fact]
    public void EffectiveChance_Null_DefaultsToOne()
    {
        // Arrange
        _specification.Chance = null;

        // Act/Assert
        Assert.Equal(1.0f, _roller.EffectiveChance);
    }

    [Fact]
    public void EffectiveChance_WithSpecButNoAdjustment_ReturnsSpecValue()
    {
        // Arrange
        _specification.Chance = 0.75f;

        // Act/Assert
        Assert.Equal(0.75f, _roller.EffectiveChance);
    }

    [Theory]
    [InlineData(0.2f, 0.7f)]
    [InlineData(-0.1f, 0.4f)]
    [InlineData(0.5f, 1.0f)] // Clamped to 1
    [InlineData(-0.6f, 0.0f)] // Clamped to 0
    public void EffectiveChance_WithVariousAdjustments_ReturnsExpectedValue(float adjustment, float expected)
    {
        // Arrange
        _specification.Chance = 0.5f;

        // Act
        var result = _roller.TryAdjustChance(adjustment);

        // Assert
        Assert.True(result);
        Assert.Equal(expected, _roller.EffectiveChance);
    }

    #endregion

    #region CanRoll

    [Fact]
    public void CanRoll_NoCap_AlwaysTrue()
    {
        // Arrange
        _specification.MaxActivations = null;
        _specification.MaxUsageCount = null;

        // Act/Assert
        Assert.True(_roller.CanRoll);
    }

    [Fact]
    public void CanRoll_BelowMaxUsage_ReturnsTrue()
    {
        // Arrange
        _specification.MaxActivations = null;
        _specification.MaxUsageCount = 3;

        // Act/Assert
        Assert.True(_roller.CanRoll);
    }

    [Fact]
    public void CanRoll_AtMaxUsage_ReturnsFalse()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Start);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.Always);

        _specification.MaxActivations = null;
        _specification.MaxUsageCount = 2;

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);
        var result2 = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result);
        Assert.Equal(ModifierRollResult.Activated, result2);
        Assert.False(_roller.CanRoll);
    }

    [Fact]
    public void CanRoll_AtMaxActivations_ReturnsFalse()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Start);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.Always);

        _specification.MaxActivations = 2;
        _specification.MaxUsageCount = 3;

        // Act
        var result = _roller.Roll(EngagementPhase.Start, null);
        var result2 = _roller.Roll(EngagementPhase.Start, null);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result);
        Assert.Equal(ModifierRollResult.Activated, result2);
        Assert.False(_roller.CanRoll);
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
        Assert.Equal(0.6f, _roller.EffectiveChance);
    }

    [Fact]
    public void TryAdjustChance_AfterRoll_ReturnsFalse()
    {
        // Arrange
        _specification.Chance = 0.5f;

        _roller.Roll(EngagementPhase.Start, null);

        // Act
        var result = _roller.TryAdjustChance(0.1f);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region Roll

    [Fact]
    public void Roll_WrongPhase_ReturnsInvalidRoll()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Start);

        _specification.Chance = 0.5f;

        // Act
        var result = _roller.Roll(EngagementPhase.PreStrike, null);

        // Assert
        Assert.Equal(ModifierRollResult.InvalidRoll, result);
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
    }

    [Fact]
    public void Roll_ConditionAlways_MetWithAnyCondition()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.Always);

        _specification.Chance = 0.5f;

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, EngagementModifierRollCondition.OnStrike);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result);
    }

    [Fact]
    public void Roll_ConditionAlways_MetWithNullCondition()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.Always);

        _specification.Chance = 0.5f;

        var conditions = (IEnumerable<EngagementModifierRollCondition>?)Enum.GetValues(typeof(EngagementModifierRollCondition));

        // Act/Assert
        var result = _roller.Roll(EngagementPhase.Strike, null);
        Assert.Equal(ModifierRollResult.Activated, result);

        foreach (var condition in conditions!)
        {
            result = _roller.Roll(EngagementPhase.Strike, condition);
            Assert.Equal(ModifierRollResult.Activated, result);
        }
    }

    [Fact]
    public void Roll_ConditionSpecific_NotMet_ReturnsNotEligible()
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
    }

    [Fact]
    public void Roll_WithEffectiveChanceZero_ReturnsFailed()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.OnStrike);

        _specification.Chance = 0.5f;

        _roller.TryAdjustChance(-0.6f); // EffectiveChance clamped to 0

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(ModifierRollResult.Failed, result);
        Assert.Equal(1, _roller.RollAttempts);
    }

    [Fact]
    public void Roll_NoChanceSpec_SucceedsAlways()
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
        Assert.Equal(1, _roller.RollAttempts);
        Assert.Equal(1, _roller.RollsSucceeded);
    }
    
    [Fact]
    public void Roll_Failure_TracksOnlyAttempt()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.Always);

        _specification.Chance = 0;

        _mockRoller.Setup(r => r.Roll(It.IsAny<double>(), It.IsAny<double>()))
            .Returns(.1);

        // Act
        _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(1, _roller.RollAttempts);
        Assert.Equal(0, _roller.RollsSucceeded);
    }

    [Fact]
    public void Roll_SecondCallInSameWindow_CachedResult_Active()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.Always);
        _mockModifier.SetupGet(m => m.Persistence)
            .Returns(EngagementModifierPersistence.Matchup);

        _specification.Chance = null;
        
        _mockRoller.Setup(r => r.Roll(It.IsAny<double>(), It.IsAny<double>()))
            .Returns(1);

        _roller.Roll(EngagementPhase.Strike, null); // activates

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null); // should be cached as Active

        // Assert
        Assert.Equal(ModifierRollResult.Active, result);
        Assert.Equal(1, _roller.RollsSucceeded); // still only one success recorded
    }

    [Fact]
    public void Roll_SecondCallInSameWindow_CachedResult_Failed()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.Always);
        _mockModifier.SetupGet(m => m.Persistence)
            .Returns(EngagementModifierPersistence.Matchup);

        _specification.Chance = 0;
        
        _mockRoller.Setup(r => r.Roll(It.IsAny<double>(), It.IsAny<double>()))
            .Returns(1);

        _roller.Roll(EngagementPhase.Strike, null); // fails (cached as failed)

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null); // should be cached as Failed

        // Assert
        Assert.Equal(ModifierRollResult.Failed, result);
        Assert.Equal(0, _roller.RollsSucceeded); // still no success recorded
    }

    [Fact]
    public void Roll_AfterBeginStrike_EnablesNewRoll_StrikeFrequency()
    {
        // Arrange
        _mockModifier.SetupGet(m => m.Phase)
            .Returns(EngagementPhase.Strike);
        _mockModifier.SetupGet(m => m.Condition)
            .Returns(EngagementModifierRollCondition.Always);

        _specification.Chance = null;
        
        _mockRoller.Setup(r => r.Roll(It.IsAny<double>(), It.IsAny<double>()))
            .Returns(1);

        _roller.Roll(EngagementPhase.Strike, null);

        Assert.Equal(ModifierRollResult.Activated, _roller.Roll(EngagementPhase.Strike, null)); // cached Active

        _roller.BeginStrike();

        // Act
        var result = _roller.Roll(EngagementPhase.Strike, null);

        // Assert
        Assert.Equal(ModifierRollResult.Activated, result); // can roll again!
    }

    #endregion
}