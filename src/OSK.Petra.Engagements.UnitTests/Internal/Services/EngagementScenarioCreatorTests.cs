using Moq;
using OSK.Petra.Engagements.Enumerators.Fixed;
using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests.Internal.Services;

public class EngagementScenarioCreatorTests
{
    #region Variables

    private readonly EngagementScenarioCreator _creator;

    #endregion

    #region Constructors

    public EngagementScenarioCreatorTests()
    {
        _creator = new EngagementScenarioCreator();
    }

    #endregion

    #region WithEnumerator

    [Fact]
    public void WithEnumerator_NullFactory_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _creator.WithEnumerator(null!));
    }

    [Fact]
    public void WithEnumerator_ValidFactory_ScenarioCreatesEnumeratorFromFactory()
    {
        // Arrange
        var enumerator = new Mock<IEngagementMatchupEnumerator>().Object;

        // Act
        var result = _creator.WithEnumerator(_ => enumerator);

        // Assert
        Assert.Same(_creator, result);
        Assert.Same(enumerator, _creator.Build().CreateEnumerator());
    }

    #endregion

    #region WithGlobalModifier

    [Fact]
    public void WithGlobalModifier_NullModifier_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _creator.WithGlobalModifier(null!));
    }

    [Theory]
    [InlineData(EngagementModifierScope.Global)]
    [InlineData(EngagementModifierScope.Entity)]
    public void WithGlobalModifier_GlobalOrEntityScope_AddsModifier(EngagementModifierScope scope)
    {
        // Arrange
        var modifier = new Mock<IEngagementModifier>();
        modifier.Setup(m => m.Scope).Returns(scope);

        // Act
        var result = _creator.WithGlobalModifier(modifier.Object);

        // Assert
        Assert.Same(_creator, result);
        Assert.Contains(modifier.Object, _creator.Build().GlobalModifiers);
    }

    [Theory]
    [InlineData(EngagementModifierScope.Matchup)]
    [InlineData(EngagementModifierScope.Participant)]
    [InlineData(EngagementModifierScope.Team)]
    [InlineData(EngagementModifierScope.Adversary)]
    [InlineData(EngagementModifierScope.Owner)]
    [InlineData(EngagementModifierScope.Enemy)]
    public void WithGlobalModifier_NonGlobalScope_IgnoresModifier(EngagementModifierScope scope)
    {
        // Arrange
        var modifier = new Mock<IEngagementModifier>();
        modifier.Setup(m => m.Scope).Returns(scope);

        // Act
        _creator.WithGlobalModifier(modifier.Object);

        // Assert
        Assert.DoesNotContain(modifier.Object, _creator.Build().GlobalModifiers);
    }

    #endregion

    #region WithMatchup

    [Fact]
    public void WithMatchup_DefaultMatchup_ThrowsInvalidOperationException()
    {
        // Arrange
        // A default struct skips the constructor, leaving both participants null
        var incompleteMatch = default(EngagementMatchup);

        // Act/Assert
        Assert.Throws<InvalidOperationException>(() => _creator.WithMatchup(incompleteMatch));
    }

    [Fact]
    public void WithMatchup_ValidMatchup_AddsMatchupParticipants()
    {
        // Arrange
        var initiator = new Mock<IEngagementParticipant>();
        var target = new Mock<IEngagementParticipant>();
        var matchup = new EngagementMatchup(initiator.Object, target.Object, 5f);

        // Act
        var result = _creator.WithMatchup(matchup);

        // Assert
        Assert.Same(_creator, result);
        Assert.Equal([initiator.Object, target.Object], _creator.Build().Participants);
    }

    #endregion

    #region WithProperty

    [Fact]
    public void WithProperty_PropertyValue_StoresValueOnScenario()
    {
        // Arrange
        var property = new EngagementProperty<int>("testProp", 10);

        // Act
        var result = _creator.WithProperty(property, 42);

        // Assert
        Assert.Same(_creator, result);
        Assert.Equal(42, _creator.Build().ExtraProperties.Get(property));
    }

    #endregion

    #region Build

    [Fact]
    public void Build_NoEnumeratorChosen_ScenarioCreatesFixedEnumerator()
    {
        // Arrange
        var matchup = new EngagementMatchup(new Mock<IEngagementParticipant>().Object, new Mock<IEngagementParticipant>().Object, 1f);
        _creator.WithMatchup(matchup);

        // Act
        var scenario = _creator.Build();

        // Assert
        Assert.IsType<FixedEngagementEnumerator>(scenario.CreateEnumerator());
    }

    [Fact]
    public void Build_ConfiguredCreator_PassesMatchupsToEnumeratorFactory()
    {
        // Arrange
        var factoryInputs = new List<EngagementMatchup>();
        _creator.WithEnumerator(matchups =>
        {
            factoryInputs.AddRange(matchups);
            return new Mock<IEngagementMatchupEnumerator>().Object;
        });
        var first = new EngagementMatchup(new Mock<IEngagementParticipant>().Object, new Mock<IEngagementParticipant>().Object, 1f);
        var second = new EngagementMatchup(new Mock<IEngagementParticipant>().Object, new Mock<IEngagementParticipant>().Object, 2f);
        _creator.WithMatchup(first).WithMatchup(second);

        // Act
        _creator.Build().CreateEnumerator();

        // Assert
        Assert.Equal([first, second], factoryInputs);
    }

    #endregion
}
