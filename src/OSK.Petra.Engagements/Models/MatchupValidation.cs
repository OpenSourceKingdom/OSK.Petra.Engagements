namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Whether a matchup could be resolved, with a reason when it couldn't.
/// </summary>
/// <param name="status">The validation status.</param>
/// <param name="message">Why the matchup couldn't be resolved, or <see langword="null"/> for no message.</param>
public readonly struct MatchupValidation(MatchupStatus status, string? message = null)
{
    #region Static

    #endregion

    #region Variables

    /// <summary>
    /// Whether <see cref="Status"/> is <see cref="MatchupStatus.Valid"/>.
    /// </summary>
    public bool IsValid => Status is MatchupStatus.Valid;

    /// <summary>
    /// The validation status.
    /// </summary>
    public MatchupStatus Status { get; } = status;

    /// <summary>
    /// Why the matchup couldn't be resolved. Empty when there is no message.
    /// </summary>
    public string Message { get; } = message is null ? string.Empty : message;

    #endregion
}
