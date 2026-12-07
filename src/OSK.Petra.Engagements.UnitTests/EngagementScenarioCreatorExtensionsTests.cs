using Moq;
using OSK.Petra.Engagements.Enumerators.Fixed;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Engagements.UnitTests._Helpers;

namespace OSK.Petra.Engagements.UnitTests;

public class EngagementScenarioCreatorExtensionsTests
{
    #region Variables

    private readonly List<EngagementMatchup> _capturedMatchups = [];
    private readonly List<IEngagementModifier> _capturedModifiers = [];

    private readonly Mock<IDamageSource> _mockSource;
    private readonly Mock<IDamageMitigator> _mockMitigator;
    private readonly Mock<IEngagementParticipant> _mockInitiator;
    private readonly Mock<IEngagementParticipant> _mockTarget;
    private readonly Mock<IEngagementScenarioCreator> _mockCreator;

    #endregion

    #region Constructors

    public EngagementScenarioCreatorExtensionsTests()
    {
        _mockSource = new Mock<IDamageSource>();
        _mockMitigator = new Mock<IDamageMitigator>();
        _mockInitiator = new Mock<IEngagementParticipant>();
        _mockTarget = new Mock<IEngagementParticipant>();

        _mockCreator = new Mock<IEngagementScenarioCreator>();
        _mockCreator.Setup(m => m.WithMatchup(It.IsAny<EngagementMatchup>()))
            .Callback<EngagementMatchup>(_capturedMatchups.Add)
            .Returns(() => _mockCreator.Object);
        _mockCreator.Setup(m => m.WithGlobalModifier(It.IsAny<IEngagementModifier>()))
            .Callback<IEngagementModifier>(_capturedModifiers.Add)
            .Returns(() => _mockCreator.Object);
    }

    #endregion

    #region WithMatchup

    [Fact]
    public void WithMatchup_SourceAndMitigator_AddsMatchupBetweenOpposingOwners()
    {
        // Arrange

        // Act
        var result = _mockCreator.Object.WithMatchup(_mockSource.Object, _mockMitigator.Object, 5f);

        // Assert
        Assert.Same(_mockCreator.Object, result);
        var matchup = Assert.Single(_capturedMatchups);
        AssertSourceMatchup(matchup, 5f, null);
    }

    [Fact]
    public void WithMatchup_Participants_AddsMatchupWithParticipants()
    {
        // Arrange

        // Act
        var result = _mockCreator.Object.WithMatchup(_mockInitiator.Object, _mockTarget.Object, 5f);

        // Assert
        Assert.Same(_mockCreator.Object, result);
        var matchup = Assert.Single(_capturedMatchups);
        Assert.Same(_mockInitiator.Object, matchup.Initiator);
        Assert.Same(_mockTarget.Object, matchup.Target);
        Assert.Equal(5f, matchup.Distance);
        Assert.Null(matchup.AnalyzerType);
    }

    #endregion

    #region WithMatchup<TAnalyzer>

    [Fact]
    public void WithMatchupTAnalyzer_SourceAndMitigator_AddsMatchupWithAnalyzer()
    {
        // Arrange

        // Act
        _mockCreator.Object.WithMatchup<TestAnalyzer>(_mockSource.Object, _mockMitigator.Object, 5f);

        // Assert
        var matchup = Assert.Single(_capturedMatchups);
        AssertSourceMatchup(matchup, 5f, typeof(TestAnalyzer));
    }

    [Fact]
    public void WithMatchupTAnalyzer_Participants_AddsMatchupWithAnalyzer()
    {
        // Arrange

        // Act
        _mockCreator.Object.WithMatchup<TestAnalyzer>(_mockInitiator.Object, _mockTarget.Object, 5f);

        // Assert
        var matchup = Assert.Single(_capturedMatchups);
        Assert.Same(_mockInitiator.Object, matchup.Initiator);
        Assert.Same(_mockTarget.Object, matchup.Target);
        Assert.Equal(typeof(TestAnalyzer), matchup.AnalyzerType);
    }

    #endregion

    #region WithMatchups

    [Fact]
    public void WithMatchups_NullMatchups_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _mockCreator.Object.WithMatchups((IEnumerable<EngagementMatchup>)null!));
    }

    [Fact]
    public void WithMatchups_EngagementMatchups_AddsEachMatchup()
    {
        // Arrange
        var first = new EngagementMatchup(_mockInitiator.Object, _mockTarget.Object, 1f);
        var second = new EngagementMatchup(_mockTarget.Object, _mockInitiator.Object, 2f);

        // Act
        var result = _mockCreator.Object.WithMatchups([first, second]);

        // Assert
        Assert.Same(_mockCreator.Object, result);
        Assert.Equal([first, second], _capturedMatchups);
    }

    [Fact]
    public void WithMatchups_SourceMitigatorPairs_AddsMatchupPerPair()
    {
        // Arrange
        (IDamageSource, IDamageMitigator)[] pairs = [(_mockSource.Object, _mockMitigator.Object), (_mockSource.Object, _mockMitigator.Object)];

        // Act
        _mockCreator.Object.WithMatchups(pairs, 5f);

        // Assert
        Assert.Equal(2, _capturedMatchups.Count);
        Assert.All(_capturedMatchups, matchup => AssertSourceMatchup(matchup, 5f, null));
    }

    [Fact]
    public void WithMatchups_ParticipantPairs_AddsMatchupPerPair()
    {
        // Arrange
        (IEngagementParticipant, IEngagementParticipant)[] pairs = [(_mockInitiator.Object, _mockTarget.Object), (_mockTarget.Object, _mockInitiator.Object)];

        // Act
        _mockCreator.Object.WithMatchups(pairs, 5f);

        // Assert
        Assert.Equal(2, _capturedMatchups.Count);
        Assert.Same(_mockInitiator.Object, _capturedMatchups[0].Initiator);
        Assert.Same(_mockTarget.Object, _capturedMatchups[1].Initiator);
        Assert.All(_capturedMatchups, matchup => Assert.Equal(5f, matchup.Distance));
        Assert.All(_capturedMatchups, matchup => Assert.Null(matchup.AnalyzerType));
    }

    #endregion

    #region WithMatchups<TAnalyzer>

    [Fact]
    public void WithMatchupsTAnalyzer_SourceMitigatorPairs_AddsMatchupsWithAnalyzer()
    {
        // Arrange
        (IDamageSource, IDamageMitigator)[] pairs = [(_mockSource.Object, _mockMitigator.Object)];

        // Act
        _mockCreator.Object.WithMatchups<TestAnalyzer>(pairs, 5f);

        // Assert
        var matchup = Assert.Single(_capturedMatchups);
        AssertSourceMatchup(matchup, 5f, typeof(TestAnalyzer));
    }

    [Fact]
    public void WithMatchupsTAnalyzer_ParticipantPairs_AddsMatchupsWithAnalyzer()
    {
        // Arrange
        (IEngagementParticipant, IEngagementParticipant)[] pairs = [(_mockInitiator.Object, _mockTarget.Object)];

        // Act
        _mockCreator.Object.WithMatchups<TestAnalyzer>(pairs, 5f);

        // Assert
        var matchup = Assert.Single(_capturedMatchups);
        Assert.Same(_mockInitiator.Object, matchup.Initiator);
        Assert.Equal(typeof(TestAnalyzer), matchup.AnalyzerType);
    }

    #endregion

    #region WithGlobalModifiers

    [Fact]
    public void WithGlobalModifiers_NullModifiers_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _mockCreator.Object.WithGlobalModifiers(null!));
    }

    [Fact]
    public void WithGlobalModifiers_Modifiers_AddsEachModifier()
    {
        // Arrange
        var first = new Mock<IEngagementModifier>().Object;
        var second = new Mock<IEngagementModifier>().Object;

        // Act
        var result = _mockCreator.Object.WithGlobalModifiers([first, second]);

        // Assert
        Assert.Same(_mockCreator.Object, result);
        Assert.Equal([first, second], _capturedModifiers);
    }

    #endregion

    #region WithFixedEnumeration

    [Fact]
    public void WithFixedEnumeration_Called_RegistersFixedEnumeratorFactory()
    {
        // Arrange
        Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator>? factory = null;
        _mockCreator.Setup(m => m.WithEnumerator(It.IsAny<Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator>>()))
            .Callback<Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator>>(f => factory = f)
            .Returns(_mockCreator.Object);

        // Act
        var result = _mockCreator.Object.WithFixedEnumeration();

        // Assert
        Assert.Same(_mockCreator.Object, result);
        Assert.NotNull(factory);
        Assert.IsType<FixedEngagementEnumerator>(factory([]));
    }

    #endregion

    #region Helpers

    private void AssertSourceMatchup(EngagementMatchup matchup, float expectedDistance, Type? expectedAnalyzer)
    {
        Assert.Equal(0, matchup.Initiator.OwnerId);
        Assert.Equal(1, matchup.Target.OwnerId);
        Assert.Equal([_mockSource.Object], matchup.Initiator.GetComposition().DamageSources);
        Assert.Equal([_mockMitigator.Object], matchup.Target.GetComposition().DamageMitigators);
        Assert.Equal(expectedDistance, matchup.Distance);
        Assert.Equal(expectedAnalyzer, matchup.AnalyzerType);
    }

    #endregion
}
