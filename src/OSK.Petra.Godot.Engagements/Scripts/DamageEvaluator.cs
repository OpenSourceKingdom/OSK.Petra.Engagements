using Godot;
using Godot.Collections;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Engagements.Ports;
using OSK.Petra.Godot.Engagements.Data;
using System;
using System.Linq;

namespace OSK.Petra.Godot.Engagements.Scripts;

/// <summary>
/// Provides an implementation for a damage evaluator that can be configured via the Godot editor
/// </summary>
[GlobalClass]
public partial class DamageEvaluator : Node, IDamageEvaluator
{
    #region Variables

    [Export]
    private DamageEffectivenessDefinitionResource _damageEffectivenessDefinition;

    private System.Collections.Generic.Dictionary<string, (float? DefaultEffectiveness, System.Collections.Generic.Dictionary<string, float> SourceEffectivenessLookup)> _effectivenessLookup;

    #endregion

    #region Godot Overrides

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        if (_damageEffectivenessDefinition is null)
        {
            throw new ArgumentNullException(nameof(_damageEffectivenessDefinition));
        }

        _effectivenessLookup = _damageEffectivenessDefinition.EffectivenessEntries?.ToDictionary(
            entry => entry.SourceTypeId,
            entry => (entry.DefaultEffectiveness?.Value, entry.MitigatorEffectivnessCollection.ToDictionary(m => m.MitigatorTypeId, m => m.DamageEffectiveness)))
            ?? [];
    }

    #endregion

    #region IDamageEvaluator

    /// <inheritdoc/>
    public float EvaluateEffectiveness(IDamageSource damageSource, IDamageMitigator mitigator)
    {
        if (damageSource is not { TypeId: { Length: > 0 } })
        {
            return _damageEffectivenessDefinition.DefaultEffectiveness;
        }
        if (!_effectivenessLookup.TryGetValue(damageSource.TypeId, out var sourceEffectivenessEntry))
        {
            return _damageEffectivenessDefinition.DefaultEffectiveness;
        }

        if (mitigator is not { TypeId: { Length: > 0 } })
        {
            return sourceEffectivenessEntry.DefaultEffectiveness ?? _damageEffectivenessDefinition.DefaultEffectiveness;
        }

        return sourceEffectivenessEntry.SourceEffectivenessLookup is not null && sourceEffectivenessEntry.SourceEffectivenessLookup.TryGetValue(mitigator.TypeId, out var effectiveness)
                ? effectiveness
                : sourceEffectivenessEntry.DefaultEffectiveness ?? _damageEffectivenessDefinition.DefaultEffectiveness;
    }

    #endregion
}
