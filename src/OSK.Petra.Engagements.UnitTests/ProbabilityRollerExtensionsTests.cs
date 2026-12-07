using Moq;
using OSK.DataStructures;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements.UnitTests;

public class ProbabilityRollerExtensionsTests
{
    #region Variables

    private readonly Mock<IProbabilityRoller> _mockRoller;

    #endregion

    #region Constructors

    public ProbabilityRollerExtensionsTests()
    {
        _mockRoller = new Mock<IProbabilityRoller>();
    }

    #endregion

    #region Roll

    [Fact]
    public void Roll_IntegerRange_RollsBetweenMinAndMax()
    {
        // Arrange
        _mockRoller.Setup(m => m.Roll(2, 8)).Returns(5);

        // Act
        var result = _mockRoller.Object.Roll(new MinMax<int>(2, 8));

        // Assert
        Assert.Equal(5, result);
        _mockRoller.Verify(m => m.Roll(2, 8), Times.Once);
    }

    [Fact]
    public void Roll_FloatRange_RollsBetweenMinAndMaxAsFloat()
    {
        // Arrange
        _mockRoller.Setup(m => m.Roll(1.5d, 4.5d)).Returns(3.25d);

        // Act
        var result = _mockRoller.Object.Roll(new MinMax<float>(1.5f, 4.5f));

        // Assert
        Assert.Equal(3.25f, result);
        _mockRoller.Verify(m => m.Roll(1.5d, 4.5d), Times.Once);
    }

    #endregion
}
