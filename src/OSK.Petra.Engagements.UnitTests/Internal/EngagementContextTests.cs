using Moq;
using OSK.Petra.Engagements.Internal;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;

namespace OSK.Petra.Engagements.UnitTests.Internal;

public class EngagementContextTests
{
    #region Variables

    private readonly List<IEngagementParticipant> _participants = [];
    private readonly Mock<IEngagementScenario> _mockScenario;

    private readonly EngagementContext _context;

    #endregion

    #region Constructors

    public EngagementContextTests()
    {
        _mockScenario = new Mock<IEngagementScenario>();
        _mockScenario.SetupGet(m => m.Participants).Returns(_participants);
        _mockScenario.SetupGet(m => m.GlobalModifiers).Returns([]);

        _context = new EngagementContext(_mockScenario.Object, ProbabilityProvider.MostLikely);
    }

    #endregion

    #region EngagementContext

    [Fact]
    public void EngagementContext_NullScenario_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new EngagementContext(null!, ProbabilityProvider.MostLikely));
    }

    [Fact]
    public void EngagementContext_NullProbabilityProvider_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new EngagementContext(_mockScenario.Object, null!));
    }

    #endregion

    #region UpdateGeneration

    [Fact]
    public void UpdateGeneration_CalledAfterConstruction_IncrementsGeneration()
    {
        // Arrange
        var initialGeneration = _context.Generation;

        // Act
        _context.UpdateGeneration();

        // Assert
        Assert.Equal(0, initialGeneration);
        Assert.Equal(1, _context.Generation);
    }

    [Fact]
    public void UpdateGeneration_ScenarioParticipants_SnapshotsEachParticipantComposition()
    {
        // Arrange
        var modifier = new Mock<IEngagementModifier>();
        var specification = new EngagementModifierSpecification { Chance = 0.5f };
        modifier.Setup(m => m.GetSpecification()).Returns(specification);

        var sourceComposition = new DamageSourceComposition();
        var source = new Mock<IDamageSource>();
        source.Setup(m => m.GetComposition()).Returns(sourceComposition);

        var mitigatorComposition = new MitigatorComposition();
        var mitigator = new Mock<IDamageMitigator>();
        mitigator.Setup(m => m.GetComposition()).Returns(mitigatorComposition);

        var participantComposition = new EngagementParticipantComposition
        {
            DamageSources = [source.Object],
            DamageMitigators = [mitigator.Object],
            Modifiers = [modifier.Object]
        };
        var participant = new Mock<IEngagementParticipant>();
        participant.Setup(m => m.GetComposition()).Returns(participantComposition);
        _participants.Add(participant.Object);

        // Act
        _context.UpdateGeneration();

        // Assert
        var snapshot = _context.GetParticipantSnapshot(participant.Object);
        Assert.Same(participantComposition, snapshot.Composition);
        Assert.Same(sourceComposition, Assert.Single(snapshot.DamageSourceSnapshots).Composition);
        Assert.Same(mitigatorComposition, Assert.Single(snapshot.MitigatorSnapshots).Composition);
        var modifierSnapshot = Assert.Single(snapshot.ModifierSnapshots);
        Assert.Same(modifier.Object, modifierSnapshot.Modifier);
        Assert.Same(specification, modifierSnapshot.Specification);
        Assert.Single(_context.ParticipantSnapshots);
    }

    [Fact]
    public void UpdateGeneration_ParticipantRemovedFromScenario_RemovesStaleSnapshot()
    {
        // Arrange
        var participant = new Mock<IEngagementParticipant>();
        participant.Setup(m => m.GetComposition()).Returns(new EngagementParticipantComposition());
        _participants.Add(participant.Object);
        _context.UpdateGeneration();
        _participants.Clear();

        // Act
        _context.UpdateGeneration();

        // Assert
        Assert.Empty(_context.ParticipantSnapshots);
    }

    #endregion

    #region GetParticipantSnapshot

    [Fact]
    public void GetParticipantSnapshot_UnknownParticipant_ThrowsKeyNotFoundException()
    {
        // Arrange
        var participant = new Mock<IEngagementParticipant>().Object;

        // Act/Assert
        Assert.Throws<KeyNotFoundException>(() => _context.GetParticipantSnapshot(participant));
    }

    #endregion
}
