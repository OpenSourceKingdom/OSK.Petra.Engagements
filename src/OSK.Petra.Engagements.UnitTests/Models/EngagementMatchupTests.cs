using Moq;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.UnitTests._Helpers;

namespace OSK.Petra.Engagements.UnitTests.Models;

public class EngagementMatchupTests
{
    #region Variables

    private readonly IEngagementParticipant _initiator;
    private readonly IEngagementParticipant _target;

    #endregion

    #region Constructors

    public EngagementMatchupTests()
    {
        _initiator = new Mock<IEngagementParticipant>().Object;
        _target = new Mock<IEngagementParticipant>().Object;
    }

    #endregion

    #region EngagementMatchup

    [Fact]
    public void EngagementMatchup_NullInitiator_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new EngagementMatchup(null!, _target, 0f));
    }

    [Fact]
    public void EngagementMatchup_NullTarget_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new EngagementMatchup(_initiator, null!, 0f));
    }

    [Theory]
    [InlineData(-5f, 0f)]
    [InlineData(0f, 0f)]
    [InlineData(12.5f, 12.5f)]
    public void EngagementMatchup_Distance_ClampsNegativeDistanceToZero(float distance, float expected)
    {
        // Arrange

        // Act
        var matchup = new EngagementMatchup(_initiator, _target, distance);

        // Assert
        Assert.Equal(expected, matchup.Distance);
        Assert.Null(matchup.AnalyzerType);
    }

    #endregion

    #region WithAnalyzer

    [Fact]
    public void WithAnalyzer_AnalyzerType_ReturnsCopyWithAnalyzerType()
    {
        // Arrange
        var matchup = new EngagementMatchup(_initiator, _target, 4f);

        // Act
        var result = matchup.WithAnalyzer<TestAnalyzer>();

        // Assert
        Assert.Equal(typeof(TestAnalyzer), result.AnalyzerType);
        Assert.Same(_initiator, result.Initiator);
        Assert.Same(_target, result.Target);
        Assert.Equal(4f, result.Distance);
        Assert.Null(matchup.AnalyzerType);
    }

    #endregion
}
