namespace OSK.Petra.Engagements.Models;

public readonly struct MatchupValidation(MatchupStatus status, string? message = null)
{
    #region Static

    #endregion

    #region Variables

    public bool IsValid => Status is MatchupStatus.Resolved;

    public MatchupStatus Status { get; } = status;

    public string Message { get; } = message is null ? string.Empty : message;

    #endregion
}
