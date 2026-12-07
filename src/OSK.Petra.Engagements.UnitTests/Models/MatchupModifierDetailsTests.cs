using Moq;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests.Models;

public class MatchupModifierDetailsTests
{
    #region Variables

    private readonly IModifierRoller _scenarioRoller;
    private readonly IModifierRoller _matchupRoller;
    private readonly IModifierRoller _participantRoller;
    private readonly IEngagementParticipant _participant;
    private readonly IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> _participantLookup;

    private readonly MatchupModifierDetails _details;

    #endregion

    #region Constructors

    public MatchupModifierDetailsTests()
    {
        _scenarioRoller = new Mock<IModifierRoller>().Object;
        _matchupRoller = new Mock<IModifierRoller>().Object;
        _participantRoller = new Mock<IModifierRoller>().Object;
        _participant = new Mock<IEngagementParticipant>().Object;
        _participantLookup = new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>
        {
            { new EngagementParticipantComposition(), [_participantRoller] }
        };

        _details = new MatchupModifierDetails([_scenarioRoller], [_matchupRoller],
            new Dictionary<IEngagementParticipant, IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>>
            {
                { _participant, _participantLookup }
            });
    }

    #endregion

    #region AllModiifers

    [Fact]
    public void AllModiifers_ModifiersInEveryScope_ReturnsAllModifiers()
    {
        // Arrange

        // Act
        var result = _details.AllModiifers().ToArray();

        // Assert
        Assert.Equal([_scenarioRoller, _matchupRoller, _participantRoller], result);
    }

    #endregion

    #region GetParticipantModifierLookup

    [Fact]
    public void GetParticipantModifierLookup_KnownParticipant_ReturnsParticipantLookup()
    {
        // Arrange

        // Act
        var result = _details.GetParticipantModifierLookup(_participant);

        // Assert
        Assert.Same(_participantLookup, result);
    }

    [Fact]
    public void GetParticipantModifierLookup_UnknownParticipant_ReturnsEmptyLookup()
    {
        // Arrange
        var unknown = new Mock<IEngagementParticipant>().Object;

        // Act
        var result = _details.GetParticipantModifierLookup(unknown);

        // Assert
        Assert.Empty(result);
    }

    #endregion
}
