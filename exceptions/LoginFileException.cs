using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// Shows that the login data file is missing, unreadable, empty or not valid with JSON
    /// </summary>
    public class LoginFileException : Exception
    {
        /// <summary>
        /// The path of the file that caused the exception to happen
        /// </summary>
        public string FilePath { get; }

        /// <summary>
        /// Creates the exception with a message and file path
        /// </summary>
        /// <param name="message">The message that describes the error</param>
        /// <param name="filePath">The path of the file that caused the exception</param>
        public LoginFileException(string message, string filePath)
            : base(message)
        {
            FilePath = filePath;
        }

        /// <summary>
        /// Creates the exception and keeps the original exception that caused it
        /// </summary>
        /// <param name="message">The message that describes the error</param>
        /// <param name="filePath">The path of the file that caused the exception</param>
        /// <param name="innerException">The exception that is the cause of the current exception</param>
        public LoginFileException(string message, string filePath, Exception innerException)
            : base(message, innerException)
        {
            FilePath = filePath;
        }
    }
}
