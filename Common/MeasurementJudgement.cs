using System;
using System.Collections.Generic;
using System.Linq;

namespace Common
{
    // Shared by the new checked acquisition path; legacy instrument ranges are unchanged.
    public static class MeasurementJudgement
    {
        public static int ReadVoyahMosBit(byte[] data, int bit)
        {
            if (data == null || bit < 0 || bit / 8 >= data.Length)
                throw new InvalidOperationException("MOS状态报文长度不足");
            return (data[bit / 8] >> (bit % 8)) & 1;
        }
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
