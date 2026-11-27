using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// Logs system events to the log.txt file
    /// Uses the Singleton pattern, so that the entire program shares a single logger
    /// </summary>
    public class Logger
    {
        private static Logger instance;
        private const string LogFilePath = "log.txt";

        /// <summary>
        /// a private constructor so other classes cannot use "new Logger();"
        /// </summary>
        private Logger() { }

        /// <summary>
        /// Returns the Logger instance. Creating it the first time its called
        /// </summary>
        /// <returns>The shared Logger object</returns>
        public static Logger GetInstance()
        {
            if (instance == null)
            {
                instance = new Logger();
            }
            return instance;
        }

        /// <summary>
        /// Logs the timestamp to log.txt, and to the console unless showOnScreen is false
        /// </summary>
        /// <param name="message">The message that will be logged</param>
        /// <param name="showOnScreen">Whether or not it should also display on the console</param>
        public void Log(string message, bool showOnScreen = true)
        {
            string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";

            if (showOnScreen)
            {
                Console.WriteLine(line);
            }

            try
            {
                File.AppendAllText(LogFilePath, line + Environment.NewLine);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error: Failed to write to the log file. " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Error: No permission to write to the log file. " + ex.Message);
            }
        }

        /// <summary>
        /// Logs the message that was marked as an error
        /// </summary>
        /// <param name="message">The message that was flagged</param>
        public void LogError(string message)
        {
            Log("Error: " + message);
        }
    }
}
