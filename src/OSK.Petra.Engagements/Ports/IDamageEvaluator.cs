using OSK.Hexagonal.MetaData;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.Ports;

/// <summary>
/// Decides how effective a damage source is against a mitigator, for example a piercing weapon against plate armor.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Required by <see cref="Analyzers.Standard.StandardMatchupAnalyzer"/>. The library has no implementation, so you must register one.</item>
/// </list>
/// </remarks>
[HexagonalIntegration(HexagonalIntegrationType.ConsumerRequired)]
public interface IDamageEvaluator
{
    /// <summary>
    /// Gets the multiplier applied to the damage reaching <paramref name="mitigator"/>, before its protection is subtracted.
    /// </summary>
    /// <param name="damageSource">The source striking.</param>
    /// <param name="mitigator">The mitigator being struck.</param>
    /// <returns>The multiplier. 1 leaves the damage unchanged, below 1 weakens it, and above 1 strengthens it.</returns>
    float EvaluateEffectiveness(IDamageSource damageSource, IDamageMitigator mitigator);
}
