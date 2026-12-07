using Moq;
using OSK.Petra.Engagements.Internal;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements.UnitTests.Internal;

public class EngagementMatchupContextTests
{
    #region Variables

    private readonly Mock<IModifierRoller> _mockScenarioRoller;
    private readonly Mock<IModifierRoller> _mockMatchupRoller;
    private readonly Mock<IModifierRoller> _mockParticipantRoller;

    private readonly EngagementMatchupContext _context;

    #endregion

    #region Constructors

    public EngagementMatchupContextTests()
    {
        _mockScenarioRoller = new Mock<IModifierRoller>();
        _mockMatchupRoller = new Mock<IModifierRoller>();
        _mockParticipantRoller = new Mock<IModifierRoller>();

        var participant = new Mock<IEngagementParticipant>().Object;
        var composition = new EngagementParticipantComposition();
        var snapshot = new EngagementParticipantSnapshot(participant, composition, [], [], []);
        var details = new MatchupModifierDetails([_mockScenarioRoller.Object], [_mockMatchupRoller.Object],
            new Dictionary<IEngagementParticipant, IReadOnlyDictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>>>
            {
                { participant, new Dictionary<EngagementComposition, IReadOnlyCollection<IModifierRoller>> { { composition, [_mockParticipantRoller.Object] } } }
            });

        _context = new EngagementMatchupContext(new Mock<IEngagementScenario>().Object, snapshot, snapshot, details, 0f,
            new ScenarioMatchupOptions(), new Mock<IProbabilityRoller>().Object);
    }

    #endregion

    #region BeginStrike

    [Fact]
    public void BeginStrike_ModifiersInAllScopes_BeginsStrikeOnEveryModifier()
    {
        // Arrange

        // Act
        _context.BeginStrike();

        // Assert
        _mockScenarioRoller.Verify(m => m.BeginStrike(), Times.Once);
        _mockMatchupRoller.Verify(m => m.BeginStrike(), Times.Once);
        _mockParticipantRoller.Verify(m => m.BeginStrike(), Times.Once);
    }

    #endregion
}
