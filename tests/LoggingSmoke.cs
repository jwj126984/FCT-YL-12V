using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Common;

// Compiles the actual LogHelper source with a hardware-free version provider.
namespace Common { public static class CommonData { public static string Vision = "offline-test"; } }
public class LoggingSmoke
{
    public string Message;
    public void ShowMsg(string value) { Message = value; }
    public void MessageBoxShow(string value) { Message = value; }
    static string ReadShared(string path) { using (var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) using (var r = new StreamReader(f)) return r.ReadToEnd(); }
    static void Check(bool condition, string text) { if (!condition) throw new Exception(text); }
    public static int Main() { try { return Run(); } catch (Exception ex) { Console.WriteLine(ex.GetType().FullName + ": " + ex.Message); Console.WriteLine(ex.InnerException?.Message); Console.WriteLine(ex.StackTrace); return 1; } }
    static int Run()
    {
        var dir = Path.Combine(Path.GetTempPath(), "fct-log-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir); Directory.SetCurrentDirectory(dir);
        foreach (var samples in new double[][] { null, new double[0], new[] { double.NaN }, new[] { double.PositiveInfinity } })
        {
            bool rejected = false;
            try { MeasurementJudgement.RequireFirst(samples); } catch (InvalidOperationException) { rejected = true; }
            Check(rejected, "invalid sample accepted");
        }
        Check(MeasurementJudgement.InRange(0, 0, 0.1) && MeasurementJudgement.InRange(0.1, 0, 0.1), "voltage tolerance boundaries");
        Check(!MeasurementJudgement.InRange(5, 0, 0.5), "intermediate current mistaken for sleep");
        Check(!MeasurementJudgement.WakeMatches(false, 0x24, 0x20), "failed negative phase overwritten");
        Check(MeasurementJudgement.WakeMatches(true, 0x24, 0x20) && !MeasurementJudgement.WakeMatches(true, 0x06, 0x20), "mask matching");
        var closed = new byte[] { 0x68, 0xE3, 0xC6, 0x40, 0xC8 };
        var open = new byte[] { 0x69, 0x13, 0xC6, 0xC0, 0xC9 };
        Check(MeasurementJudgement.ReadVoyahMosBit(closed, 32) == 0 && MeasurementJudgement.ReadVoyahMosBit(closed, 31) == 0, "closed frame MOS states");
        Check(MeasurementJudgement.ReadVoyahMosBit(open, 32) == 1 && MeasurementJudgement.ReadVoyahMosBit(open, 31) == 1, "open frame MOS states");
        bool shortFrameRejected = false;
        try { MeasurementJudgement.ReadVoyahMosBit(new byte[4], 32); } catch (InvalidOperationException) { shortFrameRejected = true; }
        Check(shortFrameRejected, "short MOS frame accepted");
        LogHelper.Debug("中文{原样}\n第二行");
        var ui = new LoggingSmoke(); LogHelper.SetMainWindow(ui); LogHelper.ShowMsg("UI"); Check(ui.Message == "UI", "ShowMsg");
        LogHelper.SetApp(ui); LogHelper.MessageBoxShow("Dialog"); Check(ui.Message == "Dialog", "MessageBoxShow");
        using (LogHelper.Scope("trace-one", "MOSControl", "观察"))
        {
            LogHelper.Event("sample", "采集", new { value = 0.372, valid = true });
            Parallel.For(0, 1000, i => LogHelper.Debug("parallel-" + i));
        }
        LogHelper.WriteLog("错误", true); LogHelper.Flush();
        var oldPath = LogHelper.FilePath;
        var rows = ReadShared(oldPath).Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).Select(JObject.Parse).ToArray();
        Check(rows.Length == 1004, "lost/duplicate records: " + rows.Length);
        string[] keys = { "timestamp", "level", "event", "trace_id", "flow_name", "step_name", "seq", "elapsed_ms", "content", "payload" };
        foreach (var row in rows) Check(keys.All(k => row.Property(k) != null) && row.Properties().Count() == 10, "schema");
        Check(rows[1]["content"].Value<string>() == "中文{原样}\n第二行", "legacy text changed");
        var sample = rows.Single(r => (string)r["event"] == "sample");
        Check(sample["payload"].Type == JTokenType.Object && sample["payload"]["valid"].Type == JTokenType.Boolean, "payload types");
        Check((string)sample["trace_id"] == "trace-one", "trace");
        Check(rows.Last()["trace_id"].Type == JTokenType.Null, "scope leak");
        Check(rows.Select(r => (long)r["seq"]).SequenceEqual(Enumerable.Range(1, rows.Length).Select(i => (long)i)), "sequence");
        LogHelper.Init(); LogHelper.Debug("tail"); LogHelper.Shutdown();
        Check(LogHelper.FilePath != oldPath && File.ReadAllText(LogHelper.FilePath).Contains("tail"), "reinit/shutdown");
        Console.WriteLine("PASS: schema, payload types, 1000 concurrent writes, scopes, legacy messages, UI proxies, reinit, flush/shutdown. " + dir);
        return 0;
    }
}
