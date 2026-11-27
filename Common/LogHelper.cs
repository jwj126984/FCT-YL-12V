
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class LogHelper
    {
        static readonly object gate = new object();
        static readonly NLog.LogFactory factory = new NLog.LogFactory();
        static readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
        static readonly System.Threading.AsyncLocal<string[]> context = new System.Threading.AsyncLocal<string[]>();
        static NLog.Logger logger;
        static long sequence;
        public static string FilePath { get; private set; }
        public static string LastLoggingError { get; private set; }
        static LogHelper()
        {
            NLog.Common.InternalLogger.LogLevel = NLog.LogLevel.Warn;
            NLog.Common.InternalLogger.InternalEventOccurred += (sender, e) =>
            {
                if (e.Level < NLog.LogLevel.Warn) return;
                LastLoggingError = e.Message;
                System.Diagnostics.Trace.TraceError("NLog: " + e.Message);
                Console.Error.WriteLine("NLog: " + e.Message);
            };
            Init(); AppDomain.CurrentDomain.ProcessExit += (s, e) => Shutdown();
        }
        public static void Init()
        {
            lock (gate)
            {
                factory.Flush(TimeSpan.FromSeconds(3));
                var dir = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
                Directory.CreateDirectory(dir);
                string path;
                do { path = Path.Combine(dir, DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff") + "log.txt"); if (File.Exists(path)) System.Threading.Thread.Sleep(1); } while (File.Exists(path));
                var target = new NLog.Targets.FileTarget("file") { FileName = path, KeepFileOpen = true,
                    Encoding = new UTF8Encoding(false), Layout = new NLog.Layouts.JsonLayout { IncludeEventProperties = true, SuppressSpaces = true } };
                var queue = new NLog.Targets.Wrappers.AsyncTargetWrapper(target, 10000, NLog.Targets.Wrappers.AsyncTargetWrapperOverflowAction.Block);
                var config = new NLog.Config.LoggingConfiguration();
                config.AddRule(NLog.LogLevel.Trace, NLog.LogLevel.Fatal, queue);
                factory.Configuration = config;
                logger = factory.GetLogger("FCT"); FilePath = path; sequence = 0; clock.Restart();
                WriteLog($"软件版本：{CommonData.Vision}");
            }
        }
        public static void WriteLog(string msg, bool isErr = false) { Event("msg", msg, null, isErr ? "Error" : "Info"); }
        public static void Debug(string msg) { Event("msg", msg, null, "Debug"); }
        public static void Event(string name, string content, object payload = null, string level = "Info")
        {
            lock (gate)
            {
                var c = context.Value;
                var e = new NLog.LogEventInfo(NLog.LogLevel.FromString(level), "FCT", "");
                e.Properties["timestamp"] = DateTimeOffset.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz");
                e.Properties["level"] = level; e.Properties["event"] = name;
                e.Properties["trace_id"] = c?[0]; e.Properties["flow_name"] = c?[1]; e.Properties["step_name"] = c?[2];
                e.Properties["seq"] = ++sequence; e.Properties["elapsed_ms"] = clock.Elapsed.TotalMilliseconds;
                e.Properties["content"] = content ?? ""; e.Properties["payload"] = payload ?? new Dictionary<string, object>();
                logger.Log(e);
            }
        }
        public static IDisposable Scope(string trace, string flow, string step)
        {
            var prior = context.Value; context.Value = new[] { trace ?? prior?[0], flow, step };
            return new Restore(() => context.Value = prior);
        }
        sealed class Restore : IDisposable { Action action; public Restore(Action a) { action = a; } public void Dispose() { System.Threading.Interlocked.Exchange(ref action, null)?.Invoke(); } }
        public static void Flush() { factory.Flush(TimeSpan.FromSeconds(3)); }
        public static void Shutdown() { factory.Flush(TimeSpan.FromSeconds(3)); factory.Shutdown(); }

        static object MainWindow = null;
        public static void SetMainWindow(object _MainWindow)
        {
            MainWindow = _MainWindow;
        }

        public static void ShowMsg(string msg)
        {
            if (MainWindow != null)
            {
                var m = MainWindow.GetType().GetMethod("ShowMsg");

                if (m != null)
                {
                    m?.Invoke(MainWindow, new object[] { msg });
                }
            }
        }

        static object app = null;
        public static void SetApp(object _obj)
        {
            app = _obj;
        }
        public static void MessageBoxShow(string msg)
        {
            if (app != null)
            {
                var m = app.GetType().GetMethod("MessageBoxShow");

                if (m != null)
                {
                    m?.Invoke(app, new object[] { msg });
                }
            }
        }
    }
}
