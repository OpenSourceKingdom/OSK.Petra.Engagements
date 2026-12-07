using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.UnitTests.Models;

public class EngagementPropertiesTests
{
    #region Variables

    private readonly EngagementProperties _properties;

    #endregion

    #region Constructors

    public EngagementPropertiesTests()
    {
        _properties = new EngagementProperties();
    }

    #endregion

    #region Get

    [Fact]
    public void Get_UnsetProperty_ReturnsDefaultValue()
    {
        // Arrange
        var property = new EngagementProperty<int>("Armor", 12);

        // Act
        var result = _properties.Get(property);

        // Assert
        Assert.Equal(12, result);
    }

    [Fact]
    public void Get_PropertyNameWithDifferentCasing_ReturnsStoredValue()
    {
        // Arrange
        _properties.Set(new EngagementProperty<int>("Armor"), 5);

        // Act
        var result = _properties.Get(new EngagementProperty<int>("ARMOR"));

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Get_StoredValueOfConvertibleType_ReturnsConvertedValue()
    {
        // Arrange
        _properties.Set(new EngagementProperty<int>("Armor"), 5);

        // Act
        var result = _properties.Get(new EngagementProperty<float>("Armor"));

        // Assert
        Assert.Equal(5f, result);
    }

    [Fact]
    public void Get_StoredValueOfInconvertibleType_ThrowsInvalidCastException()
    {
        // Arrange
        _properties.Set(new EngagementProperty<DateTime>("Armor"), DateTime.UnixEpoch);

        // Act/Assert
        Assert.Throws<InvalidCastException>(() => _properties.Get(new EngagementProperty<int>("Armor")));
    }

    #endregion

    #region Set

    [Fact]
    public void Set_ExistingProperty_OverwritesValueAndReturnsSameInstance()
    {
        // Arrange
        var property = new EngagementProperty<string>("Name");
        _properties.Set(property, "first");

        // Act
        var result = _properties.Set(property, "second");

        // Assert
        Assert.Same(_properties, result);
        Assert.Equal("second", _properties.Get(property));
    }

    #endregion
}
