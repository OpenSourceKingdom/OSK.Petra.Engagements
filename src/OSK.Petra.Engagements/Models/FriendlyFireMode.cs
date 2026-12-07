namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Which allied matchups are allowed. Participants are allies if they share an owner, or both have the same non-null team.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>A matchup that isn't allowed is reported as <see cref="MatchupStatus.Prohibited"/>.</item>
/// </list>
/// </remarks>
public enum FriendlyFireMode
{
    /// <summary>
    /// No allied matchups are allowed. This is the default.
    /// </summary>
    Disallowed = 0,

    /// <summary>
    /// Participants with the same owner can strike each other, but teammates with different owners can't.
    /// </summary>
    OwnerAllowed,

    /// <summary>
    /// Teammates with different owners can strike each other, but participants with the same owner can't.
    /// </summary>
    TeamAllowed,

    /// <summary>
    /// Any matchup is allowed.
    /// </summary>
    Unrestricted
}
