using System;
using System.Collections.Generic;
using System.Linq;

namespace Common
{
    // Shared by the new checked acquisition path; legacy instrument ranges are unchanged.
    public static class MeasurementJudgement
    {
        public static double RequireFirst(IList<double> samples)
        {
            if (samples == null || samples.Count == 0 || samples.Any(v => double.IsNaN(v) || double.IsInfinity(v)))
                throw new InvalidOperationException("SAMPLE_INVALID: 采样为空或无效");
            return samples[0];
        }
        public static bool InRange(double value, double min, double max)
        { return !double.IsNaN(value) && !double.IsInfinity(value) && value >= min && value <= max; }
        public static bool WakeMatches(bool priorPassed, byte actual, int required)
        { return priorPassed && (actual & required) == required; }
    }
}
