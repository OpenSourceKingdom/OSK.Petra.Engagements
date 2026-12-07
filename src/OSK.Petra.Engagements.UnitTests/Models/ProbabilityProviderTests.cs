using Moq;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements.UnitTests.Models;

public class ProbabilityProviderTests
{
    #region Variables

    private readonly Mock<IProbabilityRoller> _mockRoller;
    private readonly Mock<IRandomNumberGenerator> _mockGenerator;
    private readonly Mock<Func<long, IRandomNumberGenerator>> _mockFactory;

    #endregion

    #region Constructors

    public ProbabilityProviderTests()
    {
        _mockRoller = new Mock<IProbabilityRoller>();
        _mockGenerator = new Mock<IRandomNumberGenerator>();
        _mockGenerator.Setup(m => m.NextDouble(1d, 3d)).Returns(2.5d);

        _mockFactory = new Mock<Func<long, IRandomNumberGenerator>>();
        _mockFactory.Setup(f => f(It.IsAny<long>())).Returns(_mockGenerator.Object);
    }

    #endregion

    #region FromGenerator

    [Fact]
    public void FromGenerator_NullGenerator_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => ProbabilityProvider.FromGenerator(null!));
    }

    [Fact]
    public void FromGenerator_ValidGenerator_RollsWithGenerator()
    {
        // Arrange

        // Act
        var provider = ProbabilityProvider.FromGenerator(_mockGenerator.Object);

        // Assert
        Assert.Equal(2.5d, provider.Roller.Roll(1d, 3d));
        _mockGenerator.Verify(m => m.NextDouble(1d, 3d), Times.Once);
    }

    #endregion

    #region FromFactory

    [Fact]
    public void FromFactory_NullFactory_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => ProbabilityProvider.FromFactory(null!));
    }

    [Fact]
    public void FromFactory_ValidFactory_RollsWithGenerationZeroGenerator()
    {
        // Arrange

        // Act
        var provider = ProbabilityProvider.FromFactory(_mockFactory.Object);

        // Assert
        _mockFactory.Verify(f => f(0L), Times.Once);
        Assert.Equal(2.5d, provider.Roller.Roll(1d, 3d));
    }

    #endregion

    #region FromRoller

    [Fact]
    public void FromRoller_NullRoller_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => ProbabilityProvider.FromRoller(null!));
    }

    [Fact]
    public void FromRoller_ValidRoller_UsesRoller()
    {
        // Arrange

        // Act
        var provider = ProbabilityProvider.FromRoller(_mockRoller.Object);

        // Assert
        Assert.Same(_mockRoller.Object, provider.Roller);
    }

    #endregion

    #region MostLikely

    [Theory]
    [InlineData(0d, 10d, 5d)]
    [InlineData(2d, 2d, 2d)]
    public void MostLikely_DoubleRange_RollsMidpoint(double min, double max, double expected)
    {
        // Arrange

        // Act
        var result = ProbabilityProvider.MostLikely.Roller.Roll(min, max);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region UpdateGeneration

    [Fact]
    public void UpdateGeneration_FactoryProvider_ReplacesRollerUsingGeneration()
    {
        // Arrange
        var provider = ProbabilityProvider.FromFactory(_mockFactory.Object);
        var rollerBefore = provider.Roller;

        // Act
        provider.UpdateGeneration(42);

        // Assert
        _mockFactory.Verify(f => f(42L), Times.Once);
        Assert.NotSame(rollerBefore, provider.Roller);
    }

    [Fact]
    public void UpdateGeneration_RollerProvider_KeepsRoller()
    {
        // Arrange
        var provider = ProbabilityProvider.FromRoller(_mockRoller.Object);

        // Act
        provider.UpdateGeneration(42);

        // Assert
        Assert.Same(_mockRoller.Object, provider.Roller);
    }

    [Fact]
    public void UpdateGeneration_MostLikelyProvider_KeepsRoller()
    {
        // Arrange
        var rollerBefore = ProbabilityProvider.MostLikely.Roller;

        // Act
        ProbabilityProvider.MostLikely.UpdateGeneration(42);

        // Assert
        Assert.Same(rollerBefore, ProbabilityProvider.MostLikely.Roller);
    }

    #endregion
}
