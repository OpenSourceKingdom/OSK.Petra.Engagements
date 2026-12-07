using OSK.Petra.Engagements.Enumerators.Fixed;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Internal.Services;

internal class EngagementScenarioCreator : IEngagementScenarioCreator
{
    #region Variables

    private Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator> _enumeratorFactory = matchups => new FixedEngagementEnumerator([.. matchups]);
    private readonly List<IEngagementModifier> _modifiers = []; 
    private readonly List<EngagementMatchup> _matchups = [];
    private readonly EngagementProperties _properties = new();

    #endregion

    #region IEngagementScenarioCreator

    public IEngagementScenarioCreator WithEnumerator(Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator> factory)
    {
        _enumeratorFactory = factory ?? throw new ArgumentNullException("Engagement enumerator must be specified.");
        return this;
    }

    public IEngagementScenarioCreator WithGlobalModifier(IEngagementModifier modifier)
    {
        if (modifier is null)
        {
            throw new ArgumentNullException(nameof(modifier));
        }

        if (modifier.Scope is EngagementModifierScope.Global || modifier.Scope is EngagementModifierScope.Entity)
        {
            _modifiers.Add(modifier);
        }

        return this;
    }

    public IEngagementScenarioCreator WithMatchup(EngagementMatchup matchup)
    {
        if (matchup is not { Initiator: not null, Target: not null})
        {
            throw new InvalidOperationException("Matchups must have initiator and target");
        }

        _matchups.Add(matchup);

        return this;
    }

    public IEngagementScenarioCreator WithProperty<T>(EngagementProperty<T> property, T value)
    {
        _properties.Set(property, value);

        return this;
    }

    #endregion

    #region Api

    public EngagementScenario Build()
        => _enumeratorFactory is null
            ? throw new InvalidOperationException("Engagement enumerator must be specified.")
            : new(_matchups, _modifiers, _properties, _enumeratorFactory);

    #endregion
}
