using Moq;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests.Models;

public class EngagementReportTests
{
    #region Variables

    private readonly StrikeAssessment _firstStrike;
    private readonly StrikeAssessment _secondStrike;
    private readonly StrikeAssessment _thirdStrike;

    private readonly EngagementReport _report;

    #endregion

    #region Constructors

    public EngagementReportTests()
    {
        var initiator = new Mock<IEngagementParticipant>().Object;
        var target = new Mock<IEngagementParticipant>().Object;
        _firstStrike = CreateStrike(initiator, target);
        _secondStrike = CreateStrike(target, initiator);
        _thirdStrike = CreateStrike(initiator, target);

        _report = new EngagementReport
        {
            Assessments =
            [
                CreateAssessment(initiator, target, _firstStrike, _secondStrike),
                CreateAssessment(initiator, target),
                CreateAssessment(initiator, target, _thirdStrike)
            ]
        };
    }

    #endregion

    #region ForEachStrike

    [Fact]
    public void ForEachStrike_NullAction_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _report.ForEachStrike(null!));
    }

    [Fact]
    public void ForEachStrike_MultipleAssessments_InvokesActionForEveryStrikeInOrder()
    {
        // Arrange
        var visited = new List<StrikeAssessment>();

        // Act
        _report.ForEachStrike(visited.Add);

        // Assert
        Assert.Equal([_firstStrike, _secondStrike, _thirdStrike], visited);
    }

    #endregion

    #region Helpers

    private static StrikeAssessment CreateStrike(IEngagementParticipant striker, IEngagementParticipant target)
        => new()
        {
            Striker = striker,
            Target = target,
            Impact = default!
        };

    private static MatchupAssessment CreateAssessment(IEngagementParticipant initiator, IEngagementParticipant target, params StrikeAssessment[] strikes)
        => new()
        {
            Validation = new MatchupValidation(MatchupStatus.Valid),
            Initiator = initiator,
            Target = target,
            StrikeAssessments = strikes
        };

    #endregion
}
