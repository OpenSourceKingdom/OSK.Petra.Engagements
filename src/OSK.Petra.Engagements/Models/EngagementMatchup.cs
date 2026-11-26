using OSK.Petra.Engagements.Ports;
using System;

namespace OSK.Petra.Engagements.Models;

public readonly struct EngagementMatchup
{
    #region Variables

    public EngagementParticipant Initiator { get; }

    public EngagementParticipant Target { get; }

    public float Distance { get; }

    public Type? AnalyerType { get; }

    #endregion

    #region Constructors

    public EngagementMatchup(EngagementParticipant initiator, EngagementParticipant target, float distance)
        : this(initiator, target, distance, null)
    {
    }

    private EngagementMatchup(EngagementParticipant initiator, EngagementParticipant target, float distance, Type? analyzerType)
    {
        Initiator = initiator ?? throw new ArgumentNullException(nameof(initiator));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Distance = distance < 0 ? 0 : distance;
        AnalyerType = analyzerType;
    }

    #endregion

    #region Api

    public EngagementMatchup WithAnalyzer<TAnalyzer>()
        where TAnalyzer : IEngagementMatchupAnalyzer
        => new(Initiator, Target, Distance, typeof(TAnalyzer));

    #endregion
}
