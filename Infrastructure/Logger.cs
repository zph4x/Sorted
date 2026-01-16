using System;
using System.IO;

namespace Sorted.Infrastructure
{
    /// <summary>
    /// Provides simple logging functionality to a text file.
    /// </summary>
    public static class Logger
    {
        private const string LogFileName = "error.log";

        /// <summary>
        /// Logs an exception to the error log file.
        /// </summary>
        /// <param name="ex">The exception to log.</param>
        public static void Log(Exception ex)
        {
            Log(ex.ToString());
        }

        /// <summary>
        /// Logs a message to the error log file.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public static void Log(string message)
        {
            try
            {
                string logEntry = string.Format("{0}: {1}{2}", DateTime.Now, message, Environment.NewLine);
                File.AppendAllText(LogFileName, logEntry);
            }
            catch
            {
                // If logging fails, we silently swallow the error to avoid crashing the application
            }
        }
    }
}
