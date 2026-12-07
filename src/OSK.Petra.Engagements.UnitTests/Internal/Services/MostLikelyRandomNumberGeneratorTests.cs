using OSK.Petra.Engagements.Internal.Services;

namespace OSK.Petra.Engagements.UnitTests.Internal.Services;

public class MostLikelyRandomNumberGeneratorTests
{
    #region Variables

    private readonly MostLikelyRandomNumberGenerator _generator;

    #endregion

    #region Constructors

    public MostLikelyRandomNumberGeneratorTests()
    {
        _generator = new MostLikelyRandomNumberGenerator();
    }

    #endregion

    #region Clone

    [Fact]
    public void Clone_Called_ReturnsNewGenerator()
    {
        // Arrange

        // Act
        var clone = _generator.Clone();

        // Assert
        Assert.IsType<MostLikelyRandomNumberGenerator>(clone);
        Assert.NotSame(_generator, clone);
    }

    #endregion

    #region GetState

    [Fact]
    public void GetState_Called_ThrowsNotImplementedException()
    {
        // Arrange/Act/Assert
        Assert.Throws<NotImplementedException>(() => _generator.GetState());
    }

    #endregion

    #region NextDouble

    [Theory]
    [InlineData(2d, 2d, 2d)]
    [InlineData(0d, 1d, 0.5d)]
    [InlineData(-4d, 10d, 3d)]
    public void NextDouble_Range_ReturnsMidpoint(double min, double max, double expected)
    {
        // Arrange

        // Act
        var result = _generator.NextDouble(min, max);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region NextInteger

    [Theory]
    [InlineData(5, 5, 5)]
    [InlineData(0, 10, 5)]
    [InlineData(1, 4, 2)]
    public void NextInteger_Range_ReturnsTruncatedMidpoint(int min, int max, int expected)
    {
        // Arrange

        // Act
        var result = _generator.NextInteger(min, max);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion
}
