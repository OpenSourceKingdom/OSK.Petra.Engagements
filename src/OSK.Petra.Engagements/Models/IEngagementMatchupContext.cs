using OSK.Petra.Engagements.Options;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Everything an analyzer needs to assess one matchup.
/// </summary>
public interface IEngagementMatchupContext
{
    /// <summary>
    /// The scenario the matchup belongs to.
    /// </summary>
    IEngagementScenario Scenario { get; }

    /// <summary>
    /// The roller to use for every random outcome in the matchup, so results follow the configured <see cref="ProbabilityProvider"/>.
    /// </summary>
    IProbabilityRoller ProbabilityRoller { get; }

    /// <summary>
    /// The participant that strikes first.
    /// </summary>
    EngagementParticipantSnapshot Initiator { get; }

    /// <summary>
    /// The participant that is struck first.
    /// </summary>
    EngagementParticipantSnapshot Target { get; }

    /// <summary>
    /// The distance between the participants.
    /// </summary>
    float StrikeDistance { get; }

    /// <summary>
    /// The modifier rollers that can apply in this matchup.
    /// </summary>
    MatchupModifierDetails ModifierDetails { get; }

    /// <summary>
    /// The matchup options for the run. Never <see langword="null"/>; defaults are used when none were given.
    /// </summary>
    ScenarioMatchupOptions Options { get; }

    /// <summary>
    /// Starts a new strike, letting every <see cref="ModifierRollFrequency.Strike"/> modifier roll again.
    /// </summary>
    void BeginStrike();
}
