using Moq;
using OSK.Petra.Engagements.Enumerators.Fixed;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests.Enumerators.Fixed;

public class FixedEngagementEnumeratorTests
{
    #region Variables

    private readonly IEngagementContext _context;
    private readonly EngagementMatchup _first;
    private readonly EngagementMatchup _second;

    private readonly FixedEngagementEnumerator _enumerator;

    #endregion

    #region Constructors

    public FixedEngagementEnumeratorTests()
    {
        _context = new Mock<IEngagementContext>().Object;
        var initiator = new Mock<IEngagementParticipant>().Object;
        var target = new Mock<IEngagementParticipant>().Object;
        _first = new EngagementMatchup(initiator, target, 1f);
        _second = new EngagementMatchup(target, initiator, 2f);

        _enumerator = new FixedEngagementEnumerator([_first, _second]);
    }

    #endregion

    #region TryGetNextMatchup

    [Fact]
    public void TryGetNextMatchup_FirstCall_ReturnsFirstMatchup()
    {
        // Arrange

        // Act
        var result = _enumerator.TryGetNextMatchup(_context, out var matchup);

        // Assert
        Assert.True(result);
        Assert.Equal(_first, matchup);
    }

    [Fact]
    public void TryGetNextMatchup_SecondCall_ReturnsNextMatchupInOrder()
    {
        // Arrange
        _enumerator.TryGetNextMatchup(_context, out _);

        // Act
        var result = _enumerator.TryGetNextMatchup(_context, out var matchup);

        // Assert
        Assert.True(result);
        Assert.Equal(_second, matchup);
    }

    [Fact]
    public void TryGetNextMatchup_AllMatchupsReturned_ReturnsFalseWithNullMatchup()
    {
        // Arrange
        _enumerator.TryGetNextMatchup(_context, out _);
        _enumerator.TryGetNextMatchup(_context, out _);

        // Act
        var result = _enumerator.TryGetNextMatchup(_context, out var matchup);

        // Assert
        Assert.False(result);
        Assert.Null(matchup);
    }

    #endregion
}
