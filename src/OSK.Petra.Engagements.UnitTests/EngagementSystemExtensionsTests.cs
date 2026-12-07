using Moq;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;

namespace OSK.Petra.Engagements.UnitTests;

public class EngagementSystemExtensionsTests
{
    #region Variables

    private readonly Mock<IEngagementParticipant> _mockInitiator;
    private readonly Mock<IEngagementParticipant> _mockTarget;
    private readonly Mock<IEngagementSystem> _mockSystem;

    #endregion

    #region Constructors

    public EngagementSystemExtensionsTests()
    {
        _mockInitiator = new Mock<IEngagementParticipant>();
        _mockTarget = new Mock<IEngagementParticipant>();
        _mockSystem = new Mock<IEngagementSystem>();
    }

    #endregion

    #region PredictEngagement

    [Fact]
    public void PredictEngagement_NullConfiguration_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _mockSystem.Object.PredictEngagement((Action<IEngagementScenarioCreator>)null!));
    }

    [Fact]
    public void PredictEngagement_ConfigurationWithoutEnumerator_ThrowsInvalidOperationException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidOperationException>(() => _mockSystem.Object.PredictEngagement(creator => { }));
    }

    [Fact]
    public void PredictEngagement_ValidConfiguration_PredictsConfiguredScenario()
    {
        // Arrange
        var options = new ScenarioPredictionOptions();
        var expected = new EngagementPrediction { Favor = new() };
        IEngagementScenario? scenario = null;
        _mockSystem.Setup(m => m.PredictEngagement(It.IsAny<IEngagementScenario>(), options))
            .Callback<IEngagementScenario, ScenarioPredictionOptions?>((s, _) => scenario = s)
            .Returns(expected);

        // Act
        var result = _mockSystem.Object.PredictEngagement(
            creator => creator.WithFixedEnumeration().WithMatchup(_mockInitiator.Object, _mockTarget.Object), options);

        // Assert
        Assert.Same(expected, result);
        Assert.NotNull(scenario);
        Assert.Equal([_mockInitiator.Object, _mockTarget.Object], scenario.Participants);
    }

    #endregion

    #region AssessEngagement

    [Fact]
    public void AssessEngagement_NullConfiguration_ThrowsArgumentNullException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentNullException>(() => _mockSystem.Object.AssessEngagement((Action<IEngagementScenarioCreator>)null!));
    }

    [Fact]
    public void AssessEngagement_ConfigurationWithoutEnumerator_ThrowsInvalidOperationException()
    {
        // Arrange/Act/Assert
        Assert.Throws<InvalidOperationException>(() => _mockSystem.Object.AssessEngagement(creator => { }));
    }

    [Fact]
    public void AssessEngagement_ValidConfiguration_AssessesConfiguredScenario()
    {
        // Arrange
        var options = new ScenarioAssessmentOptions();
        var expected = new EngagementReport();
        IEngagementScenario? scenario = null;
        _mockSystem.Setup(m => m.AssessEngagement(It.IsAny<IEngagementScenario>(), options))
            .Callback<IEngagementScenario, ScenarioAssessmentOptions?>((s, _) => scenario = s)
            .Returns(expected);

        // Act
        var result = _mockSystem.Object.AssessEngagement(
            creator => creator.WithFixedEnumeration().WithMatchup(_mockInitiator.Object, _mockTarget.Object), options);

        // Assert
        Assert.Same(expected, result);
        Assert.NotNull(scenario);
        Assert.Equal([_mockInitiator.Object, _mockTarget.Object], scenario.Participants);
    }

    #endregion
}
