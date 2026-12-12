using ChorbyModManager.Core.Mods;
using System;
using System.IO;

namespace ChorbyModManager.Core
{
    public static class Logger
    {
        public static string logFile1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_logs", "latest.log");
        public static string logFile2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_logs", "last.log");

        private static StreamWriter logger;
        private static readonly object cleaner = new object();

        public static void Initializer()
        {
            if (File.Exists(logFile1))
            {
                if (File.Exists(logFile2))
                {
                    File.Delete(logFile2);
                }

                File.Move(logFile1, logFile2);
            }
            else
            {
                string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_logs");
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }

            logger = new StreamWriter(logFile1, true)
            {
                AutoFlush = true
            };

            LogTime("Logger initialized");
        }

        public static void Log(string text)
        {
            if (ConfigHandler.config.EnableDebugLogging)
            {
                lock (cleaner)
                {
                    logger?.WriteLine(text);
                }
            }
        }

        public static void LogTime(string text)
        {
            if (ConfigHandler.config.EnableDebugLogging)
            {
                lock (cleaner)
                {
                    logger?.WriteLine($"[{DateTime.Now:HH:mm:ss}] {text}");
                }
            }
        }

        public static void LogWarning(string text)
        {
            if (ConfigHandler.config.EnableDebugLogging)
            {
                lock (cleaner)
                {
                    logger?.WriteLine($"[?] {text}");
                }
            }
        }

        public static void LogError(string text)
        {
            if (ConfigHandler.config.EnableDebugLogging)
            {
                lock (cleaner)
                {
                    logger?.WriteLine($"[!!!] {text}");
                }
            }
        }

        public static void Cleanup()
        {
            lock (cleaner)
            {
                LogTime("Logger disposed");
                logger?.Flush();
                logger?.Dispose();
                logger = null;
            }
        }
    }
}
