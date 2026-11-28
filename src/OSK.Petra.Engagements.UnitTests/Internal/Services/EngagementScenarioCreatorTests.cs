using Moq;
using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;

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
        var ex = Assert.Throws<ArgumentNullException>(() => _creator.WithEnumerator(null!));
    }

    [Fact]
    public void WithEnumerator_ValidFactory_StoresFactory()
    {
        // Arrange
        var dummyEnum = new Mock<IEngagementMatchupEnumerator>();
        var factory = (Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator>)(_ => dummyEnum.Object);

        // Act
        var result = _creator.WithEnumerator(factory);

        // Assert
        Assert.Same(_creator, result); 

        // Build should succeed now
        var scenario = _creator.Build();
        var createdEnum = scenario.CreateEnumerator();
        Assert.Same(dummyEnum.Object, createdEnum);
        Assert.NotNull(createdEnum);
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
    public void WithGlobalModifier_ValidScope_AddsToModifiers(EngagementModifierScope scope)
    {
        // Arrange
        var mockMod = new Mock<IEngagementModifier>();
        mockMod.Setup(m => m.Scope).Returns(scope);

        // Act
        _creator.WithGlobalModifier(mockMod.Object);

        // Build the scenario
        var scenario = BuildScenarioWithRequiredComponents();
        var globals = scenario.GlobalModifiers;

        // Assert
        Assert.Contains(mockMod.Object, globals);
    }

    [Theory]
    [InlineData(EngagementModifierScope.Matchup)]
    [InlineData(EngagementModifierScope.Participant)]
    [InlineData(EngagementModifierScope.Team)]
    [InlineData(EngagementModifierScope.Adversary)]
    [InlineData(EngagementModifierScope.Owner)]
    public void WithGlobalModifier_InvalidScope_DoesNotAdd(EngagementModifierScope scope)
    {
        // Arrange
        var mockMod = new Mock<IEngagementModifier>();
        mockMod.Setup(m => m.Scope).Returns(scope);

        // Act
        _creator.WithGlobalModifier(mockMod.Object);

        // Build the scenario
        var scenario = BuildScenarioWithRequiredComponents();
        var globals = scenario.GlobalModifiers;

        // Assert
        Assert.DoesNotContain(mockMod.Object, globals);
    }

    #endregion

    #region WithMatchup

    [Fact]
    public void WithMatchup_IncompleteMatchup_ThrowsInvalidOperationException()
    {
        // Arrange
        // Create a default matchup struct with null participants using default constructor
        var incompleteMatch = default(EngagementMatchup);

        // Act
        var ex = Assert.Throws<InvalidOperationException>(() => _creator.WithMatchup(incompleteMatch));

        // Assert
        Assert.Equal("Matchups must have initiator and target", ex.Message);
    }

    [Fact]
    public void WithMatchup_ValidMatchup_AddsToMatchups()
    {
        // Arrange
        var initiator = new Mock<IEngagementParticipant>();
        var target = new Mock<IEngagementParticipant>();
        var matchup = new EngagementMatchup(initiator.Object, target.Object, 5f);

        // Act
        _creator.WithMatchup(matchup);

        // Build
        var scenario = BuildScenarioWithRequiredComponents();
        // Assert
        Assert.Contains(initiator.Object, scenario.Participants);
        Assert.Contains(target.Object, scenario.Participants);
    }

    #endregion

    #region WithProperty

    [Fact]
    public void WithProperty_SetsPropertyValue()
    {
        // Arrange
        var prop = new EngagementProperty<int>("testProp", 10);
        const int value = 42;

        // Act
        _creator.WithProperty(prop, value);

        // Build
        var scenario = BuildScenarioWithRequiredComponents();

        // Assert
        var retrieved = scenario.ExtraProperties.Get(prop);
        Assert.Equal(value, retrieved);
    }

    #endregion

    #region Build

    [Fact]
    public void Build_MissingEnumerator_ThrowsInvalidOperationException()
    {
        // Arrange - no enumerator set

        // Act
        var ex = Assert.Throws<InvalidOperationException>(() => _creator.Build());

        // Assert
        Assert.Equal("Engagement enumerator must be specified.", ex.Message);
    }

    [Fact]
    public void Build_ValidScenario_ReturnsEngagementScenarioWithCorrectComponents()
    {
        // Arrange
        var factory = (Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator>)(_ => new Mock<IEngagementMatchupEnumerator>().Object);
        _creator.WithEnumerator(factory);
        var initiator = new Mock<IEngagementParticipant>();
        var target = new Mock<IEngagementParticipant>();
        _creator.WithMatchup(new EngagementMatchup(initiator.Object, target.Object, 10f));
        var mod = new Mock<IEngagementModifier>();
        mod.Setup(m => m.Scope).Returns(EngagementModifierScope.Global);
        _creator.WithGlobalModifier(mod.Object);
        var prop = new EngagementProperty<string>("MyProp", "default");
        _creator.WithProperty(prop, "value");

        // Act
        var scenario = _creator.Build();

        // Assert
        var participants = scenario.Participants.ToList(); // enumeration
        Assert.Equal(2, participants.Count);
        Assert.Contains(mod.Object, scenario.GlobalModifiers);
        Assert.Equal("value", scenario.ExtraProperties.Get(prop));
    }

    #endregion

    #region Helpers

    private IEngagementScenario BuildScenarioWithRequiredComponents()
    {
        var factory = (Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator>)(_ => new Mock<IEngagementMatchupEnumerator>().Object);
        _creator.WithEnumerator(factory);
        return _creator.Build();
    }

    #endregion
}
