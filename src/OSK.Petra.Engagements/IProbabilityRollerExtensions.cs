using OSK.DataStructures;
using OSK.Petra.Engagements.Models;
using OSK.Petra.Probabilities.Ports;
using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements;

public static class IProbabilityRollerExtensions
{
    extension(IProbabilityRoller roller)
    {
        #region Roll

        public int Roll(MinMax<int> minMax)
            => roller.Roll(minMax.Min, minMax.Max);

        public float Roll(MinMax<float> minMax)
            => (float)roller.Roll(minMax.Min, minMax.Max);

        #endregion
    }
}
