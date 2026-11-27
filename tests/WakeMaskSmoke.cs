using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Common.UDS;

public static class WakeMaskSmoke
{
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    public static int Main()
    {
        try
        {
            var receive = typeof(ZCData).GetMethod("ObserveWake", BindingFlags.NonPublic | BindingFlags.Static);
            Action<long, byte> emit = (sequence, mask) => receive.Invoke(null, new object[] { (uint)0x580, new byte[] { 0, 0, 0, mask }, sequence, 0L });
            emit(1, 0x10); // stale matching frame must not satisfy the next wait
            var t = Task.Run(() => ZCData.WaitVoyahWakeMask(0x10, 1000));
            Thread.Sleep(100); emit(2, 0x04);
            Thread.Sleep(100); Check(!t.IsCompleted, "non-target frame must not finish wait");
            emit(3, 0x14);
            Check(t.Result == 0x14, "expected actual matching frame");
            var timeout = Task.Run(() => ZCData.WaitVoyahWakeMask(0x01, 300));
            Thread.Sleep(100); emit(4, 0x04);
            Check(timeout.Result == 0x04, "timeout must report actual last frame");
            Check(ZCData.WaitVoyahWakeMask(0x01, 100) == null, "no frame must remain unknown");
            Console.WriteLine("PASS: stale frame, delayed target, multi-bit mask, timeout and no-frame cases");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
