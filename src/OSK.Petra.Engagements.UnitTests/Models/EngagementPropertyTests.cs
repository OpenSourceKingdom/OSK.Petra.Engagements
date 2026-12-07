using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests.Models;

public class EngagementPropertyTests
{
    #region EngagementProperty

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EngagementProperty_InvalidName_ThrowsArgumentException(string? name)
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentException>(() => new EngagementProperty<int>(name!));
    }

    [Fact]
    public void EngagementProperty_ValidName_StoresNameAndDefaultValue()
    {
        // Arrange

        // Act
        var property = new EngagementProperty<int>("Armor", 7);

        // Assert
        Assert.Equal("Armor", property.Name);
        Assert.Equal(7, property.DefaultValue);
    }

    #endregion
}
