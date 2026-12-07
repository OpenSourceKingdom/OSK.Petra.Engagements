using Moq;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests;

public class DictionaryExtensionsTests
{
    #region Variables

    private readonly EngagementComposition _composition;
    private readonly IEngagementModifier _modifier;
    private readonly IEngagementParticipant _holder;

    private readonly Dictionary<EngagementComposition, List<AppliedEngagementModifier>> _lookup;

    #endregion

    #region Constructors

    public DictionaryExtensionsTests()
    {
        _composition = new EngagementParticipantComposition();
        _modifier = new Mock<IEngagementModifier>().Object;
        _holder = new Mock<IEngagementParticipant>().Object;

        _lookup = [];
    }

    #endregion

    #region Merge

    [Fact]
    public void Merge_NullOther_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _lookup.Merge(null!));
    }

    [Fact]
    public void Merge_NewKey_AddsCopyOfAppliedModifiers()
    {
        // Arrange
        var applied = CreateApplied(_holder, 2, 1);
        var other = new Dictionary<EngagementComposition, List<AppliedEngagementModifier>> { { _composition, [applied] } };

        // Act
        _lookup.Merge(other);

        // Assert
        var merged = Assert.Single(_lookup[_composition]);
        Assert.NotSame(applied, merged);
        Assert.Same(_modifier, merged.Modifier);
        Assert.Same(_holder, merged.Holder);
        Assert.Equal(2, merged.UsageAttempts);
        Assert.Equal(1, merged.AppliedCount);
    }

    [Fact]
    public void Merge_SameModifierAndHolder_ReplacesExistingCounts()
    {
        // Arrange
        _lookup[_composition] = [CreateApplied(_holder, 1, 1)];
        var other = new Dictionary<EngagementComposition, List<AppliedEngagementModifier>> { { _composition, [CreateApplied(_holder, 3, 2)] } };

        // Act
        _lookup.Merge(other);

        // Assert
        var merged = Assert.Single(_lookup[_composition]);
        Assert.Equal(3, merged.UsageAttempts);
        Assert.Equal(2, merged.AppliedCount);
    }

    [Fact]
    public void Merge_SameModifierDifferentHolder_AppendsModifier()
    {
        // Arrange
        var otherHolder = new Mock<IEngagementParticipant>().Object;
        _lookup[_composition] = [CreateApplied(_holder, 1, 1)];
        var other = new Dictionary<EngagementComposition, List<AppliedEngagementModifier>> { { _composition, [CreateApplied(otherHolder, 1, 1)] } };

        // Act
        _lookup.Merge(other);

        // Assert
        Assert.Equal(2, _lookup[_composition].Count);
        Assert.Same(otherHolder, _lookup[_composition][1].Holder);
    }

    #endregion

    #region Helpers

    private AppliedEngagementModifier CreateApplied(IEngagementParticipant holder, int attempts, int applied)
        => new(_modifier, holder)
        {
            UsageAttempts = attempts,
            AppliedCount = applied
        };

    #endregion
}
