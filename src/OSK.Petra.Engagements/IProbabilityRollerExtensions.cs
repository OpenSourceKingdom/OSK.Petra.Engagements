using OSK.DataStructures;
using OSK.Petra.Probabilities.Ports;

namespace OSK.Petra.Engagements;

/// <summary>
/// Lets an <see cref="IProbabilityRoller"/> roll directly from the <see cref="MinMax{T}"/> ranges used in compositions.
/// </summary>
public static class IProbabilityRollerExtensions
{
    extension(IProbabilityRoller roller)
    {
        #region Roll

        /// <summary>
        /// Rolls a value within <paramref name="minMax"/>.
        /// </summary>
        /// <param name="minMax">The range to roll within.</param>
        /// <returns>The rolled value.</returns>
        public int Roll(MinMax<int> minMax)
            => roller.Roll(minMax.Min, minMax.Max);

        /// <summary>
        /// Rolls a value within <paramref name="minMax"/>.
        /// </summary>
        /// <param name="minMax">The range to roll within.</param>
        /// <returns>The rolled value.</returns>
        public float Roll(MinMax<float> minMax)
            => (float)roller.Roll(minMax.Min, minMax.Max);

        #endregion
    }
}
