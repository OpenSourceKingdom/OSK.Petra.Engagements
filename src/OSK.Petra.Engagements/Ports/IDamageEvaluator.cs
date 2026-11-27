using OSK.Hexagonal.MetaData;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.Ports;

[HexagonalIntegration(HexagonalIntegrationType.ConsumerRequired)]
public interface IDamageEvaluator
{
    float EvaluateEffectiveness(IDamageSource damageSource, IDamageMitigator mitigator);
}
