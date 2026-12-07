using Moq;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests;

public class EngagementParticipantTests
{
    #region Variables

    private readonly IDamageSource _source;
    private readonly IDamageMitigator _mitigator;
    private readonly IEngagementModifier _modifier;

    private readonly EngagementParticipant _participant;

    #endregion

    #region Constructors

    public EngagementParticipantTests()
    {
        _source = new Mock<IDamageSource>().Object;
        _mitigator = new Mock<IDamageMitigator>().Object;
        _modifier = new Mock<IEngagementModifier>().Object;

        _participant = new EngagementParticipant(3, [_source], [_mitigator], [_modifier])
        {
            TeamId = 7,
            CounterStrikeChance = 0.4f
        };
    }

    #endregion

    #region EngagementParticipant

    [Fact]
    public void EngagementParticipant_NullDamageSources_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new EngagementParticipant(1, null!, Array.Empty<IDamageMitigator>()));
    }

    [Fact]
    public void EngagementParticipant_NullMitigators_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => new EngagementParticipant(1, Array.Empty<IDamageSource>(), (IEnumerable<IDamageMitigator>)null!));
    }

    #endregion

    #region GetComposition

    [Fact]
    public void GetComposition_ConfiguredParticipant_ReturnsParticipantComposition()
    {
        // Arrange

        // Act
        var composition = _participant.GetComposition();

        // Assert
        Assert.Equal([_source], composition.DamageSources);
        Assert.Equal([_mitigator], composition.DamageMitigators);
        Assert.Equal([_modifier], composition.Modifiers);
        Assert.Equal(0.4f, composition.CounterStrikeChance);
        Assert.Same(_participant.ExtraProperties, composition.ExtraProperties);
    }

    [Fact]
    public void GetComposition_SourcesOnlyWithoutModifiers_ReturnsEmptyMitigatorsAndModifiers()
    {
        // Arrange
        var participant = new EngagementParticipant(1, [_source]);

        // Act
        var composition = participant.GetComposition();

        // Assert
        Assert.Equal([_source], composition.DamageSources);
        Assert.Empty(composition.DamageMitigators);
        Assert.Empty(composition.Modifiers);
    }

    [Fact]
    public void GetComposition_MitigatorsOnly_ReturnsEmptyDamageSources()
    {
        // Arrange
        var participant = new EngagementParticipant(1, [_mitigator]);

        // Act
        var composition = participant.GetComposition();

        // Assert
        Assert.Empty(composition.DamageSources);
        Assert.Equal([_mitigator], composition.DamageMitigators);
    }

    #endregion
}
