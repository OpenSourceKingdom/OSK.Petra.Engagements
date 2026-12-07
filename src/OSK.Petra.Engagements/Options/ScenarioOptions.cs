namespace OSK.Petra.Engagements.Options;

/// <summary>
/// Settings shared by assessment and prediction runs.
/// </summary>
public abstract class ScenarioOptions
{
    #region Variables

    /// <summary>
    /// Rules applied to every matchup. When <see langword="null"/>, the defaults of <see cref="ScenarioMatchupOptions"/> are used.
    /// </summary>
    public ScenarioMatchupOptions? MatchupOptions { get; init; }

    #endregion
}
