using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// One initiator attacking one target at a given distance.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>A <see langword="default"/> instance has no participants and is rejected by <see cref="IEngagementScenarioCreator.WithMatchup(EngagementMatchup)"/>.</item>
/// </list>
/// </remarks>
public readonly struct EngagementMatchup
{
    #region Variables

    /// <summary>
    /// The participant that strikes first.
    /// </summary>
    public IEngagementParticipant Initiator { get; }

    /// <summary>
    /// The participant that is struck first.
    /// </summary>
    public IEngagementParticipant Target { get; }

    /// <summary>
    /// The distance between the participants, never negative. A damage source can only strike if its <see cref="DamageSourceComposition.StrikeRange"/> contains this distance.
    /// </summary>
    public float Distance { get; }

    /// <summary>
    /// The analyzer that assesses this matchup, or <see langword="null"/> to use the scenario or system default.
    /// </summary>
    public Type? AnalyzerType { get; }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a matchup that uses the default analyzer.
    /// </summary>
    /// <param name="initiator">The participant that strikes first.</param>
    /// <param name="target">The participant that is struck first.</param>
    /// <param name="distance">The distance between the participants. Negative values are treated as 0.</param>
    /// <exception cref="ArgumentNullException"><paramref name="initiator"/> or <paramref name="target"/> is <see langword="null"/>.</exception>
    public EngagementMatchup(IEngagementParticipant initiator, IEngagementParticipant target, float distance)
        : this(initiator, target, distance, null)
    {
    }

    private EngagementMatchup(IEngagementParticipant initiator, IEngagementParticipant target, float distance, Type? analyzerType)
    {
        Initiator = initiator ?? throw new ArgumentNullException(nameof(initiator));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Distance = distance < 0 ? 0 : distance;
        AnalyzerType = analyzerType;
    }

    #endregion

    #region Api

    /// <summary>
    /// Returns a copy of this matchup that is assessed by <typeparamref name="TAnalyzer"/>.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The analyzer is created through the service provider, so its dependencies must be registered.</item>
    /// </list>
    /// </remarks>
    /// <typeparam name="TAnalyzer">The analyzer to use, overriding the scenario and system defaults.</typeparam>
    /// <returns>The copy. This instance is unchanged.</returns>
    public EngagementMatchup WithAnalyzer<TAnalyzer>()
        where TAnalyzer : IEngagementMatchupAnalyzer
        => new(Initiator, Target, Distance, typeof(TAnalyzer));

    #endregion
}
