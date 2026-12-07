namespace OSK.Petra.Engagements.Options;

/// <summary>
/// Settings for one call to <see cref="Ports.IEngagementSystem.PredictEngagement"/>.
/// </summary>
public class ScenarioPredictionOptions: ScenarioOptions
{
    /// <summary>
    /// How many times the scenario is run. Predictions average the results of every run. Defaults to 1.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>A value of 0 or less runs nothing and returns no predictions.</item>
    /// </list>
    /// </remarks>
    public long SampleAmount { get; init; } = 1;
}
