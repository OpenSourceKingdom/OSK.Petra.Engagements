namespace OSK.Petra.Engagements.Models;

public enum EngagementModifierScope 
{
    /// <summary>
    /// Modifier applies to the entity itself, and anything beneath it
    /// </summary>
    Entity,

    /// <summary>
    /// The modifier applies to the participant, and anything beneath it
    /// </summary>
    Participant,

    /// <summary>
    /// The modifier applies to the participant owner, and every participant beneath it
    /// </summary>
    Owner,

    /// <summary>
    /// The modifier applies to the participant's team, and every participant within it
    /// </summary>
    Team,

    /// <summary>
    /// The opposing side in a matchup
    /// </summary>
    Adversary,

    /// <summary>
    /// The modifier applies to the enemy team as a whole
    /// </summary>
    Enemy,

    /// <summary>
    /// The modifier applies to all participants in the matchup
    /// </summary>
    Matchup,

    /// <summary>
    /// The modifier applies to all participants in the scenario
    /// </summary>
    Global
}
