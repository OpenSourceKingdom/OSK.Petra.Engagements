using Moq;
using OSK.Petra.Engagements.Internal;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests.Internal;

public class EngagementScenarioTests
{
    #region Variables

    private readonly IEngagementParticipant _initiator;
    private readonly IEngagementParticipant _firstTarget;
    private readonly IEngagementParticipant _secondTarget;
    private readonly EngagementMatchup[] _matchups;
    private readonly Mock<IEngagementMatchupEnumerator> _mockEnumerator;
    private readonly List<IEnumerable<EngagementMatchup>> _factoryInputs = [];

    private readonly EngagementScenario _scenario;

    #endregion

    #region Constructors

    public EngagementScenarioTests()
    {
        _initiator = new Mock<IEngagementParticipant>().Object;
        _firstTarget = new Mock<IEngagementParticipant>().Object;
        _secondTarget = new Mock<IEngagementParticipant>().Object;
        _matchups =
        [
            new EngagementMatchup(_initiator, _firstTarget, 0f),
            new EngagementMatchup(_initiator, _secondTarget, 0f)
        ];
        _mockEnumerator = new Mock<IEngagementMatchupEnumerator>();

        _scenario = new EngagementScenario(_matchups, [], new EngagementProperties(), matchups =>
        {
            _factoryInputs.Add(matchups);
            return _mockEnumerator.Object;
        });
    }

    #endregion

    #region Participants

    [Fact]
    public void Participants_ParticipantInMultipleMatchups_ReturnsEachParticipantOnce()
    {
        // Arrange

        // Act
        var participants = _scenario.Participants.ToArray();

        // Assert
        Assert.Equal([_initiator, _firstTarget, _secondTarget], participants);
    }

    #endregion

    #region CreateEnumerator

    [Fact]
    public void CreateEnumerator_Called_CreatesEnumeratorFromScenarioMatchups()
    {
        // Arrange

        // Act
        var enumerator = _scenario.CreateEnumerator();

        // Assert
        Assert.Same(_mockEnumerator.Object, enumerator);
        Assert.Equal(_matchups, Assert.Single(_factoryInputs));
    }

    #endregion
}
